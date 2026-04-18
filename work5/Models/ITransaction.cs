namespace work5.Models
{
    public interface ITransaction
    {
        void Execute(decimal amount);
    }
}
