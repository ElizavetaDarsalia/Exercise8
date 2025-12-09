class NegativeAmountError extends Error {}
class InsufficientFundsError extends Error {}
class BankAccount {
    balance: number;
    constructor(public owner: string, initialBalance: number) {
        this.balance = initialBalance;
    }
    deposit(amount: number) {
        if (amount <= 0) {
            throw new NegativeAmountError("Amount must be positive");
        }
        this.balance += amount;
    }
    withdraw(amount: number) {
        if (amount <= 0) {
            throw new NegativeAmountError("Amount must be positive");
        }
        if (amount > this.balance) {
            throw new InsufficientFundsError("Not enough money");
        }
        this.balance -= amount;
    }
}
import * as readline from 'readline';
const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});
function ask(question: string): Promise<string> {
    return new Promise(resolve => rl.question(question, resolve));
}
async function main() {
    try {
        const name = await ask("Owner name: ");
        const balance = parseFloat(await ask("Enter balance: "));
        if (isNaN(balance)) {
            console.log("Error: Invalid number");
            rl.close();
            return;
        }
        const account = new BankAccount(name, balance);
        console.log(`Account created for ${name}`);
        let running = true;
        while (running) {
            console.log("\n1. Deposit");
            console.log("2. Withdraw");
            console.log("3. Show Balance");
            console.log("4. Exit");
            const choice = await ask("Choose (1-4): ");
            if (choice === "1") {
                try {
                    const amount = parseFloat(await ask("Amount to deposit: "));
                    account.deposit(amount);
                    console.log("Deposit successful");
                } catch (error) {
                    if (error instanceof NegativeAmountError) {
                        console.log("Error: Cannot deposit negative amount");
                    } else {
                        console.log("Error: Invalid input");
                    }
                } finally {
                    console.log("Deposit operation done");
                }
            }
            else if (choice === "2") {
                try {
                    const amount = parseFloat(await ask("Amount to withdraw: "));
                    account.withdraw(amount);
                    console.log("Withdrawal successful");
                } catch (error) {
                    if (error instanceof NegativeAmountError) {
                        console.log("Error: Cannot withdraw negative amount");
                    } else if (error instanceof InsufficientFundsError) {
                        console.log("Error: Not enough money");
                    } else {
                        console.log("Error: Invalid input");
                    }
                } finally {
                    console.log("Withdrawal operation done");
                }
            }
            else if (choice === "3") {
                console.log(`Balance: ${account.balance}`);
            }
            else if (choice === "4") {
                running = false;
                console.log("Goodbye!");
            }
            else {
                console.log("Invalid choice");
            }
        }
    } catch (error) {
        console.log("Error:", error);
    } finally {
        rl.close();
    }
}

main();