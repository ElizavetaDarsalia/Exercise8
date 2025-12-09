class NegativeAmountError(Exception):
    pass
class InsufficientFundsError(Exception):
    pass
class BankAccount:
    def __init__(self, owner, balance=0):
        self.owner = owner
        self.balance = balance
    
    def deposit(self, amount):
        if amount < 0:
            raise NegativeAmountError("Cannot deposit negative amount of money")
        self.balance += amount
        return self.balance
    def withdraw(self, amount):
        if amount < 0:
            raise NegativeAmountError("Cannot withdraw negative amount af money")
        if amount > self.balance:
            raise InsufficientFundsError("Not enough money")
        self.balance -= amount
        return self.balance
def create_account():
    while True:
        try:
            name = input("Enter owner name: ")
            amount = float(input("Enter starting balance: "))
            return BankAccount(name, amount)
        except ValueError:
            print("Error: Please enter a valid number")
def main():
    account = create_account()
    while True:
        print("\n1. Deposit")
        print("2. Withdraw")
        print("3. Check balance")
        print("4. Exit")
        choice = input("Choose (1-4): ")
        if choice == "1":
            try:
                amount = float(input("Amount to deposit: "))
                account.deposit(amount)
            except ValueError:
                print("Error: Enter a valid number")
            except NegativeAmountError:
                print("Error: Cannot deposit negative amount")
            else:
                print("Deposit successful")
            finally:
                print("Operation complete")
        
        elif choice == "2":
            try:
                amount = float(input("Amount to withdraw: "))
                account.withdraw(amount)
            except ValueError:
                print("Error: Enter a valid number")
            except NegativeAmountError:
                print("Error: Cannot withdraw negative amount")
            except InsufficientFundsError:
                print("Error: Not enough money")
            else:
                print("Withdrawal successful")
            finally:
                print("Operation complete")
        
        elif choice == "3":
            print(f"Balance: ${account.balance}")
        
        elif choice == "4":
            print("Goodbye!")
            break
        else:
            print("Invalid choice")
if __name__ == "__main__":
    main()