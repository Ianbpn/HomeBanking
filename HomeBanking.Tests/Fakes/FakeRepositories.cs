using HomeBanking.Models;
using HomeBanking.Repositories.Implementations;

namespace HomeBanking.Tests.Fakes
{
    // Repositorios falsos: cumplen las mismas interfaces que los reales,
    // pero guardan los datos en listas en memoria en lugar de SQL Server.
    // Así las pruebas son rápidas y no necesitan una base de datos.

    public class FakeAccountRepository : IAccountRepository
    {
        public List<Account> Accounts { get; } = new();

        public IEnumerable<Account> GetAllAccount() => Accounts;
        public Account FindById(long id) => Accounts.FirstOrDefault(a => a.Id == id);
        public Account FindByNumber(string number) => Accounts.FirstOrDefault(a => a.Number == number);
        public IEnumerable<Account> GetAccountsByClient(long clientId) => Accounts.Where(a => a.ClientId == clientId);

        public void Save(Account account)
        {
            // La cuenta ya está en la lista, así que solo se agrega si es nueva
            if (!Accounts.Contains(account))
            {
                Accounts.Add(account);
            }
        }
    }

    public class FakeTransactionRepository : ITransactionRepository
    {
        public List<Transaction> Transactions { get; } = new();

        public IEnumerable<Transaction> GetAllTransaction() => Transactions;
        public Transaction FindById(long id) => Transactions.FirstOrDefault(t => t.Id == id);
        public void Save(Transaction transaction) => Transactions.Add(transaction);
    }

    public class FakeLoanRepository : ILoanRepository
    {
        public List<Loan> Loans { get; } = new();

        public IEnumerable<Loan> GetAllLoans() => Loans;
        public Loan GetLoanById(long id) => Loans.FirstOrDefault(l => l.Id == id);
        public void Save(Loan loan) => Loans.Add(loan);
    }

    public class FakeClientLoanRepository : IClientLoanRepository
    {
        public List<ClientLoan> ClientLoans { get; } = new();

        public void save(ClientLoan clientLoan) => ClientLoans.Add(clientLoan);
    }
}
