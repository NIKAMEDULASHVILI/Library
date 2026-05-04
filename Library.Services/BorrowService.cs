using System;
using Library.DTO.Borrowing;
using Library.Services.Interfaces.Repositories;

namespace Library.Services;

public sealed class BorrowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBorrowingRepository _borrowingRepository;

    public BorrowService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _borrowingRepository = _unitOfWork.BorrowingRepository;
    }


    public int BorrowBook(BorrowingDto borrow)
    {
        if (borrow == null) throw new ArgumentNullException(nameof(borrow));

        try
        {
            _unitOfWork.OpenConnection();
            _unitOfWork.BeginTransaction();

            borrow.BorrowDate = DateTime.UtcNow;
            var id = _borrowingRepository.Insert(borrow);

            _unitOfWork.CommitTransaction();
            return id;
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public void ReturnBook(int borrowingId)
    {
        try
        {
            _unitOfWork.OpenConnection();

            var borrow = _borrowingRepository.GetById(borrowingId) ?? throw new InvalidOperationException("Borrowing not found");

            if (borrow.ReturnDate != null)throw new InvalidOperationException("Book already returned");

            borrow.ReturnDate = DateTime.UtcNow;

            _unitOfWork.BeginTransaction();
            _borrowingRepository.Update(borrow);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }


    public void CancelBorrowing(int borrowingId)
    {
        try
        {
            _unitOfWork.OpenConnection();
            var borrow = _borrowingRepository.GetById(borrowingId)?? throw new InvalidOperationException("Borrowing not found");

            if (borrow.IsCancelled)throw new InvalidOperationException("Borrowing is already cancelled");

            borrow.IsCancelled = true;

            _unitOfWork.BeginTransaction();
            _borrowingRepository.Update(borrow);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }
}

