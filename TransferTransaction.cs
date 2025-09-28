public class TransferTransaction{
    private Account _toAccount;
    private Account _fromAccount;
    private decimal _amount;
    private DepositTransaction _depositTransaction;
    private WithdrawTransaction _withdrawTransaction;
    private bool _executed = false;
    private bool _success = false;
    private bool _reversed = false;

    public bool Success{
        get{return _success;}
    }
    public bool Executed{
        get{return _executed;}
    }
    public bool Reversed{
        get{return _reversed;}
    }
    public TransferTransaction(Account toAccount, Account fromAccount, decimal amount){
        _toAccount = toAccount;
        _fromAccount = fromAccount;
        _amount = amount;
        _depositTransaction = new DepositTransaction(_toAccount, _amount);
        _withdrawTransaction = new WithdrawTransaction(_fromAccount, _amount); 
    }
    public void Execute(){
        if (_executed){
            throw new Exception("Cannot execute as this transaction has already been executed.");
        }
        _withdrawTransaction.Execute();
        if(_withdrawTransaction.Success){
            _depositTransaction.Execute();
            if(!_depositTransaction.Success){
                _depositTransaction.Rollback();
            }else{
                _success = true;
            }
        }  
        _executed = true;
    }
    public void Rollback(){
        if(!_executed){
            throw new Exception("The transaction has not been executed.");
        }
        if(_reversed){
            throw new Exception("The transaction has already been reversed.");
        }
        if(_withdrawTransaction.Success){
            _withdrawTransaction.Rollback();
        }
        if(_depositTransaction.Success){
            _depositTransaction.Rollback();
        }
    } 
    public void Print(){
        Console.WriteLine($"Transferred {_amount} from {_fromAccount.Name} to {_toAccount.Name}");
        Console.Write(new string(' ', 4));
        _depositTransaction.Print();
        Console.Write(new string(' ',4));
        _withdrawTransaction.Print();
    }
}