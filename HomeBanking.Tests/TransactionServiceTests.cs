using HomeBanking.DTOs;
using HomeBanking.Enums;
using HomeBanking.Exceptions;
using HomeBanking.Models;
using HomeBanking.Services.Implementations;
using HomeBanking.Tests.Fakes;

namespace HomeBanking.Tests
{
    public class TransactionServiceTests
    {
        private const long ClientId = 1;
        private const long OtherClientId = 2;

        private readonly FakeTransactionRepository _transactions = new();
        private readonly Account _origin;
        private readonly Account _destination;
        private readonly TransactionService _service;

        // xUnit crea una instancia nueva de la clase por cada prueba,
        // así que cada una arranca con estos mismos datos.
        public TransactionServiceTests()
        {
            _origin = new Account { Id = 1, Number = "VIN-001", Balance = 1000, ClientId = ClientId, Transactions = new List<Transaction>() };
            _destination = new Account { Id = 2, Number = "VIN-002", Balance = 500, ClientId = OtherClientId, Transactions = new List<Transaction>() };

            var accounts = new FakeAccountRepository();
            accounts.Accounts.Add(_origin);
            accounts.Accounts.Add(_destination);

            _service = new TransactionService(_transactions, new AccountsService(accounts));
        }

        [Fact]
        public void Transferencia_valida_mueve_el_saldo_entre_las_cuentas()
        {
            _service.AccountToAccountTransaction(ClientId, NewTransfer(amount: 300));

            Assert.Equal(700, _origin.Balance);
            Assert.Equal(800, _destination.Balance);
        }

        [Fact]
        public void Transferencia_valida_registra_un_debito_y_un_credito()
        {
            _service.AccountToAccountTransaction(ClientId, NewTransfer(amount: 300));

            Assert.Equal(2, _transactions.Transactions.Count);

            var debit = Assert.Single(_transactions.Transactions, t => t.Type == TransactionType.DEBIT);
            Assert.Equal(_origin.Id, debit.AccountId);
            Assert.Equal(-300, debit.Amount);

            var credit = Assert.Single(_transactions.Transactions, t => t.Type == TransactionType.CREDIT);
            Assert.Equal(_destination.Id, credit.AccountId);
            Assert.Equal(300, credit.Amount);
        }

        [Fact]
        public void Se_puede_transferir_todo_el_saldo()
        {
            _service.AccountToAccountTransaction(ClientId, NewTransfer(amount: 1000));

            Assert.Equal(0, _origin.Balance);
            Assert.Equal(1500, _destination.Balance);
        }

        [Fact]
        public void Sin_fondos_suficientes_se_rechaza()
        {
            AssertRejected(ClientId, NewTransfer(amount: 1001), "Esta cuenta no tiene los fondos suficientes");
        }

        [Fact]
        public void No_se_puede_transferir_desde_la_cuenta_de_otro_cliente()
        {
            // El cliente 2 intenta sacar plata de la cuenta del cliente 1
            AssertRejected(OtherClientId, NewTransfer(amount: 300), "Esta cuenta no pertenece al usuario");
        }

        [Fact]
        public void No_se_puede_transferir_a_la_misma_cuenta()
        {
            AssertRejected(ClientId, NewTransfer(amount: 300, to: "VIN-001"), "Los numeros de cuenta no pueden ser identicos");
        }

        [Fact]
        public void No_se_puede_transferir_a_una_cuenta_que_no_existe()
        {
            AssertRejected(ClientId, NewTransfer(amount: 300, to: "VIN-999"), "Una de las cuentas no a sido encontrada");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void El_monto_tiene_que_ser_mayor_a_cero(double amount)
        {
            AssertRejected(ClientId, NewTransfer(amount), "Verificar los campos vacios");
        }

        private static NewTransactionDTO NewTransfer(double amount, string to = "VIN-002")
        {
            return new NewTransactionDTO
            {
                FromAccountNumber = "VIN-001",
                ToAccountNumber = to,
                Amount = amount,
                Description = "Alquiler"
            };
        }

        // Verifica el error y también que no se haya movido plata ni guardado nada
        private void AssertRejected(long clientId, NewTransactionDTO transfer, string expectedMessage)
        {
            var error = Assert.Throws<CustomException>(() => _service.AccountToAccountTransaction(clientId, transfer));

            Assert.Equal(expectedMessage, error.message);
            Assert.Equal(400, error.statusCode);
            Assert.Equal(1000, _origin.Balance);
            Assert.Equal(500, _destination.Balance);
            Assert.Empty(_transactions.Transactions);
        }
    }
}
