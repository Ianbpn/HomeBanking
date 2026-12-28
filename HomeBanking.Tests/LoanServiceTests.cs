using HomeBanking.DTOs;
using HomeBanking.Enums;
using HomeBanking.Exceptions;
using HomeBanking.Models;
using HomeBanking.Services.Implementations;
using HomeBanking.Tests.Fakes;

namespace HomeBanking.Tests
{
    public class LoanServiceTests
    {
        private const long PersonalLoanId = 1;

        private readonly FakeTransactionRepository _transactions = new();
        private readonly FakeClientLoanRepository _clientLoans = new();
        private readonly Account _account;
        private readonly ClientDTO _client;
        private readonly LoanService _service;

        public LoanServiceTests()
        {
            _client = new ClientDTO(new Client
            {
                Id = 1,
                Accounts = new List<Account>(),
                ClientLoans = new List<ClientLoan>(),
                Cards = new List<Card>()
            });

            _account = new Account { Id = 1, Number = "VIN-001", Balance = 1000, ClientId = 1, Transactions = new List<Transaction>() };
            var otherClientAccount = new Account { Id = 2, Number = "VIN-002", Balance = 0, ClientId = 2, Transactions = new List<Transaction>() };

            var accounts = new FakeAccountRepository();
            accounts.Accounts.Add(_account);
            accounts.Accounts.Add(otherClientAccount);

            var loans = new FakeLoanRepository();
            loans.Loans.Add(new Loan { Id = PersonalLoanId, Name = "Personal", MaxAmount = 350000, Paymnets = "3,6,12,24" });

            var accountsService = new AccountsService(accounts);

            _service = new LoanService(
                loans,
                clientsService: null, // LoanRequest no lo usa
                accountsService,
                new ClientLoanService(_clientLoans),
                new TransactionService(_transactions, accountsService));
        }

        [Fact]
        public void Prestamo_aprobado_deposita_el_monto_en_la_cuenta()
        {
            _service.LoanRequest(NewRequest(amount: 100000), _client);

            Assert.Equal(101000, _account.Balance);

            var credit = Assert.Single(_transactions.Transactions);
            Assert.Equal(TransactionType.CREDIT, credit.Type);
            Assert.Equal(100000, credit.Amount);
            Assert.Equal(_account.Id, credit.AccountId);
        }

        [Fact]
        public void Prestamo_aprobado_registra_la_deuda_con_20_por_ciento_de_interes()
        {
            _service.LoanRequest(NewRequest(amount: 100000), _client);

            var debt = Assert.Single(_clientLoans.ClientLoans);
            Assert.Equal(120000, debt.Amount, precision: 2);
            Assert.Equal("12", debt.Payments);
            Assert.Equal(PersonalLoanId, debt.LoanId);
            Assert.Equal(_client.Id, debt.ClientId);
        }

        [Fact]
        public void Se_puede_pedir_exactamente_el_monto_maximo()
        {
            _service.LoanRequest(NewRequest(amount: 350000), _client);

            Assert.Equal(351000, _account.Balance);
        }

        [Fact]
        public void No_se_puede_superar_el_monto_maximo()
        {
            AssertRejected(NewRequest(amount: 350001), "El monto requerido excede el limite permitido para este prestamo", 403);
        }

        // "1" y "2" aparecen dentro del texto "3,6,12,24", pero no son opciones válidas
        [Theory]
        [InlineData("48")]
        [InlineData("1")]
        [InlineData("2")]
        public void No_se_puede_pedir_una_cantidad_de_cuotas_no_permitida(string payments)
        {
            AssertRejected(NewRequest(payments: payments), "Este prestamo no soporta esta cantidad de cuotas", 403);
        }

        [Fact]
        public void No_se_puede_pedir_un_tipo_de_prestamo_que_no_existe()
        {
            AssertRejected(NewRequest(loanId: 99), "El Tipo de prestamo no se ha encontrado", 403);
        }

        [Fact]
        public void No_se_puede_depositar_en_la_cuenta_de_otro_cliente()
        {
            AssertRejected(NewRequest(account: "VIN-002"), "La cuenta no pertenece al Usuario", 400);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void El_monto_tiene_que_ser_mayor_a_cero(double amount)
        {
            AssertRejected(NewRequest(amount: amount), "Verificar los campos vacios", 403);
        }

        private static LoanApplicationDTO NewRequest(long loanId = PersonalLoanId, string account = "VIN-001", double amount = 100000, string payments = "12")
        {
            return new LoanApplicationDTO(loanId, account, amount, payments);
        }

        // Verifica el error y también que no se haya depositado ni guardado nada
        private void AssertRejected(LoanApplicationDTO request, string expectedMessage, int expectedStatusCode)
        {
            var error = Assert.Throws<CustomException>(() => _service.LoanRequest(request, _client));

            Assert.Equal(expectedMessage, error.message);
            Assert.Equal(expectedStatusCode, error.statusCode);
            Assert.Equal(1000, _account.Balance);
            Assert.Empty(_transactions.Transactions);
            Assert.Empty(_clientLoans.ClientLoans);
        }
    }
}
