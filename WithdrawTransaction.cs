public class WithdrawTransaction{
    private Account _account;
    private decimal _amount;
    private bool _executed = false;
    private bool _success = false;
    private bool _reversed = false;

    public bool Success{
        get{return _success;}
    }
    public bool Executed{
        get {return _executed;}
    }
    public bool Reversed{
        get {return _reversed;}
    }
    public WithdrawTransaction(Account account, decimal amount){
        _account = account;
        _amount = amount;
    } 
    /// Flip _executed to true.
    /// Perform withdrawal, set _success to true.
    /// If _execute already true, throw an exception.
    public void Execute(){
        if (_executed){
            throw new Exception("Cannot execute this transaction as it has already been executed. ");
        }
        _executed = true;
        _success = _account.Withdraw(_amount);
    }
    /// If the transaction has been executed, allow user to rollback (undo).
    /// If there has been no execution, throw an exception.
    /// Keep track of if the transaction has been rolled back.
    /// If there has already been a rollback, throw an exception.
    public void Rollback(){
        if (!_executed){
            throw new Exception("The transaction has not been executed");
        }
        if (_reversed){
            throw new Exception("The transaction has already been rolled back. ");
        }
        _reversed = true;
        _success = _account.Deposit(_amount);
    }
    public void Print(){
        if(!_success){
            Console.WriteLine("The withdrawal was not successful, $0 has been withdrawn.");
        }else{
            if(!_reversed){
              Console.WriteLine($"The withdrawal was successful, ${_amount} has been withdrawn. The transaction has not been reversed. ");
            }else{
                Console.WriteLine($"The transaction was succesful, ${_amount} has been withdrawn. The transaction has been reversed.");
            }
        }
    }
}