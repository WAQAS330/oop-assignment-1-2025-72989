public interface IBorrowable
{
    bool CheckBorrowed();
    void Borrow();
    void ReturnTool();
}