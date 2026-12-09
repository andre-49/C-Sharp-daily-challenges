using System;

public enum TransactionType
{
  Deposit,
  Withdrawal
}

public static class TransactionValidator
{
  public static bool Validate(
      TransactionType type,
      decimal amount,
      decimal balance)
  {
    if (amount <= 0) return false;
    if (type is TransactionType.Withdrawal)
    {
      if (amount > balance) return false;
    }
    if (balance < 0) return false;
    if (type is not TransactionType.Deposit && type is not TransactionType.Withdrawal)
      return false;
    return true;
  }
}