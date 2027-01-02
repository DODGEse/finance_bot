using FinanceBot.Services;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace FinanceBot.CommandHandler;

public class CommandHandler
{
    async public Task OnStartAsync(ITelegramBotClient telegramBot, DatabaseService dbService, long chatID, string? username, CancellationToken cancellationToken)
    {

        bool result = await dbService.RegisterUserIfNotExistsAsync(chatID, username, cancellationToken);

        if (result == true)
        {
            await telegramBot.SendMessage(
                chatId: chatID,
                text: "Профиль успешно создан!",
                cancellationToken: cancellationToken
            );
        }
        else
        {
            await telegramBot.SendMessage(
                chatId: chatID,
                text: $"С возвращением, {username}",
                cancellationToken: cancellationToken
            );
        }

        var mainMenu = new ReplyKeyboardMarkup(new[]
        {
                    new KeyboardButton[] {"+ Доход", "+ Расход"},
                    new KeyboardButton[] {"Показать баланс"},
                })
        {
            ResizeKeyboard = true
        };

        await telegramBot.SendMessage(
            chatId: chatID,
            text: "Выберите действие:",
            cancellationToken: cancellationToken,
            replyMarkup: mainMenu
        );
    }

    public async Task OnIncomeAsync(ITelegramBotClient telegramBot, DatabaseService dbService, long chatID, string? username, CancellationToken cancellationToken)
    {
        
    }

    public async Task OnExpenseAsync(ITelegramBotClient telegramBot, DatabaseService dbService, long chatID, string? username, CancellationToken cancellationToken)
    {

    }

    async public Task OnCheckAccountBalanceAsync(ITelegramBotClient telegramBot, DatabaseService dbService, long chatID, CancellationToken cancellationToken)
    {
        decimal returnedBalance = await dbService.CheckAccountBalance(chatID, cancellationToken);

        await telegramBot.SendMessage(
        text: $"Ваш баланc = {returnedBalance}",
        cancellationToken: cancellationToken,
        chatId: chatID
        );
    }
}