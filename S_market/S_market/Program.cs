using System;
using System.IO;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using System.Collections.Generic;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Payments;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Http.Headers;

namespace S_market
{
    class BotHandler
    {
        private readonly TelegramBotClient _botClient;
        private CancellationTokenSource _cts = new();
        private ReceiverOptions _receiverOptions;
        public BotHandler(string token)
        {
            _botClient = new TelegramBotClient(token);
            _receiverOptions = new ReceiverOptions()
            {
                AllowedUpdates = new UpdateType[] { UpdateType.Message, UpdateType.CallbackQuery, UpdateType.MyChatMember }, // Receive only Message and CallbackQuery updates
                ThrowPendingUpdates = true, // Discard pending updates when restarting
            };
        }
        public async Task StartReceivingUpdatesAsync()
        {
            _botClient.StartReceiving
                (updateHandler: UpdateHandler,
                 pollingErrorHandler: ErrorHandler,
                 receiverOptions: _receiverOptions,
                 cancellationToken: _cts.Token);
            Console.WriteLine("Bot started receiving updates.");
            Console.ReadLine();
        }
        private async Task UpdateHandler(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Type == UpdateType.MyChatMember)
            {
                long user = update.MyChatMember.From.Id;
                string member =  update.MyChatMember.NewChatMember.Status.ToString();
                await Member(user, member);
            }
            else if (await chack_user(update) == false)
            {

                long? mess = null;
                if (update.Type == UpdateType.Message) { mess = update.Message.Chat.Id; }
                else if (update.Type == UpdateType.CallbackQuery) { mess = update.CallbackQuery.Message.Chat.Id; }
                else { mess = 6652673598; }
                
                    if (await subscribe(update))
                    {
                        var replyKeyboard = new ReplyKeyboardMarkup(new[] { new KeyboardButton[] { "Покупки", "О нас", "Корзина" }, new KeyboardButton[] { "Профиль" } }) { ResizeKeyboard = true }; await _botClient.SendTextMessageAsync(update.Message.Chat.Id, $"Вы подписались", replyMarkup: replyKeyboard);
                    }
                    else
                    {
                    await _botClient.SendTextMessageAsync(chatId: mess, text: "Пожалуйста, Для дальнейшего действия нужно подписаться.", replyMarkup: new ReplyKeyboardMarkup(new[] { new KeyboardButton("+ ПОДПИСАТЬСЯ") { RequestContact = true } }));
                    await _botClient.SendTextMessageAsync(mess, "Вы не подписались.");
                    await _botClient.SendTextMessageAsync(mess, "Подпишитесь пожалуйста!");
                    }    
            }

            else if (update.Type == UpdateType.Message)
               {
                    if (update.Message.Text == "Покупки")
                    {
                        await SendStartMenu(update.Message.Chat.Id);
                    }
                    else if (update.Message.Text == "Корзина")
                    {
                        await ReaFresh(update.Message.Chat.Id);
                    }
                    else if (update.Message.Text == "Меню" || update.Message.Text == "/menu" || update.Message.Text == "/start")
                    {
                        var replyKeyboard = new ReplyKeyboardMarkup(new[] { new KeyboardButton[] { "Покупки", "О нас", "Корзина" }, new KeyboardButton[] { "Профиль" } }) { ResizeKeyboard = true }; await _botClient.SendTextMessageAsync(update.Message.Chat.Id, $"Ваш меню", replyMarkup: replyKeyboard);
                    }
                    else if (update.Message.Text == "О нас")
                    {
                        await _botClient.SendTextMessageAsync(update.Message.Chat.Id, "Мы – команда, специализирующаяся на покупке и доставке товаров в Таджикистан из Китая! 🇹🇯 Доставка авто – от 2$ за кг, авиа – от 6$ за кг. ✈️ Наши номера: 781058181 и 917703754. 📞 С нами шопинг становится проще! 😉");
                    }
                    /*else if (update.Message.Text == "spider")
                    {
                        await Spider();
                    }
                    else if (update.Message.Text.Substring(0, 7) == "spider2")
                    {
                        await Spider2(int.Parse(update.Message.Text.Substring(7)));
                    }
                    else if (update.Message.Text.Substring(0, 7) == "spider3")
                    {
                        await Spider3(int.Parse(update.Message.Text.Substring(7)));
                    }
                    else if (update.Message.Text == "spider4")
                    {
                        await Spider4();
                    }*/
                    else if(update.Message.Text == "Профиль")
                    {
                        await Profile(update.Message.Chat.Id);
                    }
                    else
                    {
                        await _botClient.SendTextMessageAsync(update.Message.Chat.Id, ".............");
                    }
               }
                else if (update.Type == UpdateType.CallbackQuery)
                {
                    long category = long.Parse(update.CallbackQuery.Data);
                    if (category == 1)
                    {
                        await SendG(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 2)
                    {
                        await SendG(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 3)
                    {
                        await SendG(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 4)
                    {
                        await SendG(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 5)
                    {
                        await SendG(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 6)
                    {
                        await SendG(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 17)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "🧑 Вы выбрали категорию верхняя мужская зимняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 27)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "🧑 Вы выбрали категорию верхняя мужская весенняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 37)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "🧑 Вы выбрали категорию нижняя мужская зимняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 47)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "🧑 Вы выбрали категорию нижняя мужская весенняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 57)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "🧑 Вы выбрали категорию мужская зимняя обувь.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 67)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "🧑 Вы выбрали категорию мужская весенняя обувь.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 18)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "👩 Вы выбрали категорию верхняя женская зимняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 28)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "👩 Вы выбрали категорию верхняя женская весенняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 38)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "👩 Вы выбрали категорию нижняя женская зимняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 48)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "👩 Вы выбрали категорию нижняя женская весенняя одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 58)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "👩 Вы выбрали категорию женская зимняя обувь.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 68)
                    {
                        await _botClient.DeleteMessageAsync(chatId: update.CallbackQuery.Message.Chat.Id, messageId: update.CallbackQuery.Message.MessageId, cancellationToken: new CancellationToken());
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "👩 Вы выбрали категорию женская весенняя обувь.");
                        await Send(update.CallbackQuery.Message.Chat.Id, long.Parse(category.ToString().Substring(0, 1)), int.Parse(category.ToString().Substring(1)));
                    }
                    else if (category == 7)
                    {
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "Вы выбрали категорию детская одежда.");
                        await Send(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 8)
                    {
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "Вы выбрали категорию разное.");
                        await Send(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 9)
                    {
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "Вы выбрали категорию техника.");
                        await Send(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 10)
                    {
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "Вы выбрали категорию все для строительство.");
                        await Send(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    else if (category == 11)
                    {
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "Вы выбрали категорию уход за собой.");
                        await Send(update.CallbackQuery.Message.Chat.Id, category);
                    }
                    /*else if (category == 12)
                    {
                        await _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, "Вы выбрали категорию диски для авто.");
                        await Send(update.CallbackQuery.Message.Chat.Id, category);
                    }*/
                    else if (int.Parse(category.ToString().Substring(0, 6)) == 122010 || int.Parse(category.ToString().Substring(0, 6)) == 122011)
                    {
                        await Send(update.CallbackQuery.Message.Chat.Id, int.Parse(category.ToString().Substring(4, 2)), int.Parse(category.ToString().Substring(6, 1)), int.Parse(category.ToString().Substring(7)));
                    }
                    else if (int.Parse(category.ToString().Substring(0, 4)) == 1220)
                    {
                        await Send(update.CallbackQuery.Message.Chat.Id, int.Parse(category.ToString().Substring(4, 1)), int.Parse(category.ToString().Substring(5, 1)), int.Parse(category.ToString().Substring(6)));
                    }
                    else if (int.Parse(category.ToString().Substring(0, 4)) == 1410)
                    {
                        await BuySize(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Message.MessageId, category);
                    }
                    else if (int.Parse(category.ToString().Substring(0, 3)) == 240)
                    {
                        await BuyColor(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Message.MessageId, category);
                    }
                    else if (int.Parse(category.ToString().Substring(0, 4)) == 4040)
                    {
                        await BuyChange(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Message.MessageId, category);
                    }
                    else if (int.Parse(category.ToString().Substring(0, 4)) == 1110 || int.Parse(category.ToString().Substring(0, 4)) == 2220 || int.Parse(category.ToString().Substring(0, 4)) == 3330 || int.Parse(category.ToString().Substring(0, 4)) == 4440)
                    {
                        await SendInvoiceAsync(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Message.MessageId, category);
                    }
                    else if (int.Parse(category.ToString().Substring(0, 4)) == 1100)
                    {
                        await SaveProduc(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Message.MessageId, category);
                    }
                    else if (int.Parse(category.ToString().Substring(0, 3)) == 140)
                    {
                        await DeletSaveProduct(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Message.MessageId, category);
                    }
                }
                else
                {
                   await _botClient.SendTextMessageAsync(update.Message.Chat, "...........");
                }
        }
        private async Task SendG(long ChatId, long Category)
        {
                var buttons = new InlineKeyboardMarkup(new[]
                            {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("🧑 Мужское", $"{Category}7"),
                        InlineKeyboardButton.WithCallbackData("👩 Женское", $"{Category}8")
                     }
                        });
                await _botClient.SendTextMessageAsync(ChatId, $"📱🛒Какие одежды мужские или женские.", replyMarkup: buttons);
        }
        private async Task Profile(long id)
		{
            using(var db = new Context_Root())
			{
                var Client = db.Clients.Where(p => p.id == id).FirstOrDefault();
                await _botClient.SendTextMessageAsync(id, $"👥 Профиль\nВаш никнейм {Client.name} 👤\nВаш номер {Client.number} 📲\nВаш ID {Client.id} 📩\nВаш счет {Client.balance} 💰\nНомер карты 9762000097237746 DC 💳");
                await _botClient.SendTextMessageAsync(id, $"Ваш ID {Client.id}");
                await _botClient.SendTextMessageAsync(id, $"Номер карты 9762000097237746 DC 💳");
            }
        }
        private async Task Member(long id_user, string status)
		{

            using(var db = new Context_Root())
			{
                var search = db.Clients.Where(p => p.id == id_user).FirstOrDefault();
                if(search != null)
				{
                    if(status == "Member")
					{
                        search.admin_id = null;
                        db.SaveChanges();
					}
                    else if(status == "Kicked")
					{
                        search.admin_id = 2;
                        db.SaveChanges();
					}
				}
			}
		}

        private async Task<bool> chack_user(Update update)
        {
            if (update.Type == UpdateType.CallbackQuery)
            {
                Console.WriteLine(update.CallbackQuery.From.Id);
                using (Context_Root db = new Context_Root())
                {
                    Client user = db.Clients.FirstOrDefault(p => p.id == update.CallbackQuery.From.Id);
                    if (user == null)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            else if (update.Type == UpdateType.Message)
            {
                Console.WriteLine(update.Message.From.Id);
                using (Context_Root db = new Context_Root())
                {
                    Client user = db.Clients.FirstOrDefault(p => p.id == update.Message.From.Id);
                    if (user == null)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            else
			{
                return false;
			}
        }
        private async Task Send(long chatId, long category, int gender = 0, int skip = 0)
        {
            using (Context_Root db = new Context_Root())
            {
                string? gen = null;
                if (gender == 7)
                {
                    gen = "Мужское";
                }
                else if (gender == 8)
                {
                    gen = "Женское";
                }
                else
                { 
                    gen = "Другое";
                }
                var thing = db.Products.Where(p => p.category == category && p.gender == gen).ToList();
                //var thing = db.Products.Where(p => p.category == category).ToList();
                foreach (var product in thing.Skip(skip * 4).Take(4))
                {
                    /*List<string> photoPaths = new List<string>()
                    {
                       $"D:\\root\\photo_2024-08-16_14-12-55.jpg",
                       $"D:\\root\\photo_2024-08-16_14-12-51.jpg",
                       $"D:\\root\\photo_2024-08-16_14-10-58.jpg"
                    };*/
                    //var photoPaths = db.Products.Count(p => p.category == category);

                    /*string directoryPath = "D:\\roottoor\\Picture\\";
                    string searchTerm = $"{product.id_product}"; //Часть имени файла, которую нужно найти

                    var imageFiles = Directory.EnumerateFiles(directoryPath, "*.*") //Ищем все файлы
                        .Where(file => Path.GetFileNameWithoutExtension(file).ToLower().Contains(searchTerm.ToLower())) //Фильтруем по имени файла
                        .ToArray();

                    int? count = 0;
                    foreach (string filePath in imageFiles)
                    {
                        count++;
                    }
                    Console.WriteLine($"Найден файл: {count}");*/

                    string directoryPath = "D:\\roottoor\\Picture\\";
                    string searchTerm = $"{product.id_product}";
                    // Part of the file name you want to find
                    var photoPaths = Directory.EnumerateFiles(directoryPath, "*.*")
                        // Search all files
                        .Where(file => Path.GetFileNameWithoutExtension(file).ToLower().Contains(searchTerm.ToLower()))
                        // Filter by file name
                        .Select(file => Path.GetFullPath(file))
                        // Get full path of the file
                        .ToArray();
                    // Convert to array 
                    // Printing out the array of file paths for demonstration purposes
                    /*foreach (var file in imageFiles) 
                    {
                        Console.WriteLine(file); 
                    }*/

                    // Создаем список медиафайлов
                    var mediaGroup = new List<IAlbumInputMedia>();

                    // Добавляем каждое фото в группу медиафайлов
                    foreach (var photoPath in photoPaths)
                    {
                        mediaGroup.Add(new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead(photoPath), System.IO.Path.GetFileName(photoPath)))
                        {
                            Caption = $"Фото: {System.IO.Path.GetFileNameWithoutExtension(photoPath)}"
                        });
                    }

                    // Отправляем группу медиафайлов
                    var message = await _botClient.SendMediaGroupAsync(chatId, mediaGroup);

                    // Кнопки
                    var buttons = new InlineKeyboardMarkup(new[]
                       {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("🛒 Купить", $"1410{product.id_product}"),
                        InlineKeyboardButton.WithCallbackData("🛍 В корзину", $"1100{product.id_product}")
                     }
                   });

                    await _botClient.SendTextMessageAsync(chatId, $"🔹 {product.name.ToUpper()}\n📝 Описание: \n{product.description}\n💲 Цена: {product.price} сомон 💲 \n✨✨✨✨✨✨✨✨✨✨✨✨", replyMarkup: buttons);
                }
                int muth = ((thing.Count) - (skip * 4)) - 4;
                if (muth >= 0)
                {
                    await _botClient.SendTextMessageAsync(chatId, $"Общий число товаров {((thing.Count) - (skip * 4)) - 4} ", replyMarkup: new InlineKeyboardMarkup(new[] { new[] { InlineKeyboardButton.WithCallbackData("Нажмите сюда ⬇️", $"1220{category}{gender}{skip + 1}") } }));
                }
                else
                {
                    await _botClient.SendTextMessageAsync(chatId, $"Вы посмотрели все товары");
                }
            }
        }
        /*// Создаем список медиафайлов
        var mediaGroup = new List<IAlbumInputMedia>
        {
            new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead("D:\\root\\photo_2024-08-16_14-12-55.jpg"), "image1.jpg"))
            {
                Caption = "Фото 1: Прекрасный момент" 
            },
            new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead("D:\\root\\photo_2024-08-16_14-12-51.jpg"), "image2.jpg")) {
                Caption = "Фото 2: Прекрасный момент"
            },
            new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead("D:\\root\\photo_2024-08-16_14-10-58.jpg"), "image3.jpg"))
            {
                Caption = "Фото 3: Прекрасный момент"
            },

            //new InputMediaVideo(new InputMedia(System.IO.File.OpenRead("path_to_video.mp4"), "video.mp4"))
        };
        // Кнопки
        var buttons = new InlineKeyboardMarkup(new[]
           {
        new[]
        {
            InlineKeyboardButton.WithCallbackData("Телефон", "11"),
            InlineKeyboardButton.WithCallbackData("Аксессуары", "12")
        }
           });

        // Отправляем группу медиафайлов
        var message = await _botClient.SendMediaGroupAsync(chatId, mediaGroup);

        // Затем отправляем отдельное сообщение с общим комментарием
        await _botClient.SendTextMessageAsync(chatId, "Товары", replyMarkup: buttons);*/

        /*using (var stream = new FileStream("D:\\root\\photo_2024-08-16_14-12-55.jpg", FileMode.Open, FileAccess.Read))
        {
            var inputFile = new InputFileStream(stream); // Оборачиваем FileStream

            var buttons = new InlineKeyboardMarkup(new[]
            {
        new[]
        {
            InlineKeyboardButton.WithCallbackData("Телефон", "11"),
            InlineKeyboardButton.WithCallbackData("Аксессуары", "12")
        }
    });

            try
            {
                await _botClient.SendPhotoAsync(chatId, inputFile, caption: "Выберите категорию товаров:", replyMarkup: buttons);
            }
            catch (Exception ex)
            {
                // Обработка исключений, например, запись ошибки в лог, уведомление пользователя
                Console.WriteLine($"Ошибка отправки фото: {ex.Message}");
            }
        }*/
        private async Task BuySize(long ChatId, int Messegeid, long number)
        {
            string cate = number.ToString().Substring(4);
            int category = int.Parse(cate);
            Console.WriteLine(category);
            using (Context_Root db = new Context_Root())
            {
                Product categ = db.Products.Where(p => p.id_product == category).FirstOrDefault();
                if (categ.category == 1 || categ.category == 2)
                {
                    var buttons = new InlineKeyboardMarkup(new[]
                       {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("S", $"240{10}{category}"),
                        InlineKeyboardButton.WithCallbackData("M", $"240{20}{category}")
                     },
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("L", $"240{40}{category}"),
                        InlineKeyboardButton.WithCallbackData("XL", $"240{60}{category}")
                     },
                      new[]
                     {
                        InlineKeyboardButton.WithCallbackData("XXL", $"240{80}{category}"),
                        InlineKeyboardButton.WithCallbackData("XXXL", $"240{90}{category}")
                     }
                   });

                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите ваш размер по китайским стандартом верхняя одежда \n🔹Ваш товар {categ.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, Messegeid, $"Выберите ваш размер по китайским стандартом верхняя одежда 👕 \n🔹Ваш товар: {categ.name}", replyMarkup: buttons);
                }
                else if (categ.category == 3 || categ.category == 4)
                {
                    // Кнопки
                    var buttons = new InlineKeyboardMarkup(new[]
                       {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("S", $"240{10}{category}"),
                        InlineKeyboardButton.WithCallbackData("M", $"240{20}{category}")
                     },
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("L", $"240{40}{category}"),
                        InlineKeyboardButton.WithCallbackData("XL", $"240{60}{category}")
                     },
                      new[]
                     {
                        InlineKeyboardButton.WithCallbackData("XXL", $"240{80}{category}"),
                        InlineKeyboardButton.WithCallbackData("XXXL", $"240{90}{category}")
                     }
                   });
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите ваш размер по китайским стандартом нижнаяя одежда \n🔹Ваш товар {categ.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, Messegeid, $"Выберите ваш размер по китайским стандартом нижняя одежда 👖 \n🔹Ваш товар: {categ.name}", replyMarkup: buttons);
                }
                else if (categ.category == 5 || categ.category == 6)
                {
                    // Кнопки
                    var buttons = new InlineKeyboardMarkup(new[]
                       {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("38", $"240{10}{category}"),
                        InlineKeyboardButton.WithCallbackData("39", $"240{20}{category}")
                     },
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("40", $"240{40}{category}"),
                        InlineKeyboardButton.WithCallbackData("41", $"240{60}{category}")
                     },
                      new[]
                     {
                        InlineKeyboardButton.WithCallbackData("42", $"240{80}{category}"),
                        InlineKeyboardButton.WithCallbackData("43", $"240{90}{category}")
                     },
                       new[]
                     {
                        InlineKeyboardButton.WithCallbackData("44", $"240{99}{category}"),
                     }
                   });

                   //await _botClient.SendTextMessageAsync(ChatId, $"Выберите ваш размер по китайским стандартом обуви \n🔹Ваш товар {categ.name}", replyMarkup: buttons);
                   await _botClient.EditMessageTextAsync(ChatId, Messegeid, $"Выберите ваш размер по китайским стандартом обувь 👞🦶 \n🔹Ваш товар: {categ.name}", replyMarkup: buttons);
                }
                else if (categ.category == 7)
                {
                    // Кнопки
                    var buttons = new InlineKeyboardMarkup(new[]
                       {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("0-2 месяцов", $"240{10}{category}"),
                        InlineKeyboardButton.WithCallbackData("2-4 месяцов", $"240{20}{category}")
                     },
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("4-6 месяцов", $"240{30}{category}"),
                        InlineKeyboardButton.WithCallbackData("6-8 месяцов", $"240{40}{category}")
                     },
                      new[]
                     {
                        InlineKeyboardButton.WithCallbackData("8-10 месяцов", $"240{50}{category}"),
                        InlineKeyboardButton.WithCallbackData("10-12 месяцов", $"240{60}{category}")
                     },
                       new[]
                     {
                        InlineKeyboardButton.WithCallbackData("1 - 1,5 годов", $"240{70}{category}"),
                     }
                   });
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите размер ребенка \n🔹Ваш товар {categ.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, Messegeid, $"Выберите размер ребенка 👶 \n🔹Ваш товар: {categ.name}", replyMarkup: buttons);
                }
                else if (categ.category == 8)
                {
                    string numberr = $"40401099{categ.id_product}";
                    BuyChange(ChatId, Messegeid, long.Parse(numberr));
                }
                else if (categ.category == 9)
                {
                    string numberr = $"40401099{categ.id_product}";
                    BuyChange(ChatId, Messegeid, long.Parse(numberr));
                }
                else if (categ.category == 10)
                {
                    string numberr = $"40401099{categ.id_product}";
                    BuyChange(ChatId, Messegeid, long.Parse(numberr));
                }
                else if (categ.category == 11)
                {
                    string numberrr = $"40401099{categ.id_product}";
                    BuyChange(ChatId, Messegeid, long.Parse(numberrr));
                }
                else if (categ.category == 12)
                {
                    string numberrr = $"40401099{categ.id_product}";
                    BuyChange(ChatId, Messegeid, long.Parse(numberrr));
                }
            }
        }


        public async Task DeletSaveProduct(long ChatId, long MessageId, long info)
        {
            await _botClient.DeleteMessageAsync(chatId: ChatId, messageId: int.Parse(MessageId.ToString()), cancellationToken: new CancellationToken());
            using (Context_Root db = new Context_Root())
            {
                Order delet = db.Orders.Where(p => p.id_owner == ChatId && p.id_product == int.Parse(info.ToString().Substring(2)) && p.id_order == 121212).FirstOrDefault();
                db.RemoveRange(delet);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Статус товаров
        /// </summary>
        /// <param name="ChatId">ID пользователя</param>
        /// <returns></returns>
        public async Task ReaFresh(long ChatId)
        {
            using (Context_Root db = new Context_Root())
            {
                Dictionary<int, string> doom = new Dictionary<int, string>()
                {
                     { 1, "🔖 В сохронении"},
                     { 2, "☑ Ваш товар в обработке"},
                     { 3, "👌 Ваш товар доставляется в складе Урумчи"},
                     { 4, "🚚 Ваш товар доставляется"},
                     { 5, "🆗 Ваш товар в Худжанде"},
                     { 6, "🆗 Ваш товар в Душанбе"},
                     { 7, ""},
                     { 8, "👌 Ваш товар закончилось" }
                };
                var orders = db.Orders.Where(p => p.id_owner == ChatId && p.id_order != 121212);
                await _botClient.SendTextMessageAsync(ChatId, "ВАШИ ЗАКАЗЫ 📝");


                foreach (var product in orders)
                {
                    string directoryPath = "D:\\roottoor\\Picture\\";
                    string searchTerm = $"{product.id_product}";
                    // Part of the file name you want to find
                    var photoPaths = Directory.EnumerateFiles(directoryPath, "*.*")
                        // Search all files
                        .Where(file => Path.GetFileNameWithoutExtension(file).ToLower().Contains(searchTerm.ToLower()))
                        // Filter by file name
                        .Select(file => Path.GetFullPath(file))
                        // Get full path of the file
                        .ToArray();
                    // Convert to array 

                    // Создаем список медиафайлов
                    var mediaGroup = new List<IAlbumInputMedia>();

                    // Добавляем каждое фото в группу медиафайлов
                    foreach (var photoPath in photoPaths)
                    {
                        mediaGroup.Add(new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead(photoPath), System.IO.Path.GetFileName(photoPath)))
                        {
                            Caption = $"Фото: {System.IO.Path.GetFileNameWithoutExtension(photoPath)}"
                        });
                    }
                    // Отправляем группу медиафайлов
                    var message = await _botClient.SendMediaGroupAsync(ChatId, mediaGroup);

                    var root = db.Products.Where(p => p.id_product == product.id_product).FirstOrDefault();
                    await _botClient.SendTextMessageAsync(ChatId, $"{root.name.ToUpper()} \n📝 Описание: {root.description} \nЦвет: {product.color} \nРазмер: {product.size} \n{product.description}  \nСтатус: {doom[product.status]}");
                }

                var orders_ = db.Orders.Where(p => p.id_owner == ChatId && p.id_order == 121212);
                await _botClient.SendTextMessageAsync(ChatId, "ВАШИ СОХРОНЕНИЯ 💾");
                /**/
                foreach (var product in orders_)
                {
                    string directoryPath = "D:\\roottoor\\Picture\\";
                    string searchTerm = $"{product.id_product}";
                    // Part of the file name you want to find
                    var photoPaths = Directory.EnumerateFiles(directoryPath, "*.*")
                        // Search all files
                        .Where(file => Path.GetFileNameWithoutExtension(file).ToLower().Contains(searchTerm.ToLower()))
                        // Filter by file name
                        .Select(file => Path.GetFullPath(file))
                        // Get full path of the file
                        .ToArray();
                    // Convert to array 

                    // Создаем список медиафайлов
                    var mediaGroup = new List<IAlbumInputMedia>();

                    // Добавляем каждое фото в группу медиафайлов
                    foreach (var photoPath in photoPaths)
                    {
                        mediaGroup.Add(new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead(photoPath), System.IO.Path.GetFileName(photoPath)))
                        {
                            Caption = $"Фото: {System.IO.Path.GetFileNameWithoutExtension(photoPath)}"
                        });
                    }
                    // Отправляем группу медиафайлов
                    var message = await _botClient.SendMediaGroupAsync(ChatId, mediaGroup);
                    /**/

                    var buttons = new InlineKeyboardMarkup(new[]
                     {
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("🖇❌ Изять из Сохронения", $"140{product.id_product}")
                     },
                     new[]
                     {
                        InlineKeyboardButton.WithCallbackData("🛒 Купить", $"1410{product.id_product}"),
                     },
                     });
                    var root = db.Products.Where(p => p.id_product == product.id_product).FirstOrDefault();
                    var sentMessage = await _botClient.SendTextMessageAsync(ChatId, $"{root.name.ToUpper()} \n🔹 Описание: {root.description}  \nСтатус: {doom[product.status].ToUpper()}", replyMarkup: buttons);
                }
            }
        }

        /// <summary>
        /// Сохронения Товара
        /// </summary>
        /// <param name="ChatId">ID пользователя</param>
        /// <param name="number">Код запроса</param>
        /// <returns></returns>
        public async Task SaveProduc(long ChatId, int MessageId, long number, int? or = 1)
        {
            int id_product = int.Parse(number.ToString().Substring(4));
            using (Context_Root db = new Context_Root())
            {
                Order? root = db.Orders.Where(p => p.id_product == id_product && p.id_order == 121212 && p.id_owner == ChatId).FirstOrDefault();
                int? roots = db.Orders.Where(p => p.id_order == 121212 && p.id_owner == ChatId).Count();
                if (root == null)
                {
                    if (roots is >= 0 and <= 15)
                    {
                        Order add_order = new Order { id_order = 121212, id_product = id_product, id_owner = ChatId, status = 1 };
                        db.Add(add_order);
                        db.SaveChanges();
                        await _botClient.EditMessageTextAsync(ChatId, MessageId, "Этот товар в сохранении. 📎🖇");
                    }
                    else
                    {
                        await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Больше 15 сохранения нельзя иметь. ❌");
                    }
                }
            }
        }

        private async Task BuyColor(long ChatId, int MessageId, long number)
        {
            Dictionary<string, int> ColorDictionary = new Dictionary<string, int>()
                        {
            { "Красный", 12 },
            { "Оранжевый", 16 },
            { "Желтый", 18 },
            { "Зеленый", 24 },
            { "Синый", 33 },
            { "Фиолетовый", 44 },
            { "Розовый", 29 },
            { "Коричневый", 52 },
            { "Черный", 61 },
            { "Белый", 73 },
            { "Серый", 98 }
                        };
            Console.WriteLine(number);
            int size = int.Parse(number.ToString().Substring(3, 2));
            int id_product = int.Parse(number.ToString().Substring(5));
            Console.WriteLine($"{size}   {id_product}");
            using (Context_Root db = new Context_Root())
            {
                Product define = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                if (define.category == 1 || define.category == 2)
                {
                    Product color = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                    if (color == null || string.IsNullOrEmpty(color.color))
                    {
                        await _botClient.SendTextMessageAsync(ChatId, $"Цвет не найден");
                        return;
                    }
                    string[] colors = color.color.Split(".");

                    // Фильтруем пустые строки
                    var filteredColors = colors.Where(c => !string.IsNullOrEmpty(c)).ToArray();

                    // Теперь безопасно использовать отфильтрованный массив для поиска цвета в словаре
                    var buttons = new InlineKeyboardMarkup(filteredColors.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c, $"4040{size}{ColorDictionary[c]}{id_product}") }).ToArray());
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите цвет верхней одежды \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Выберите цвет верхней одежды 👕\n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                }
                else if (define.category == 3 || define.category == 4)
                {

                    Product color = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                    if (color == null || string.IsNullOrEmpty(color.color))
                    {
                        await _botClient.SendTextMessageAsync(ChatId, $"Цвет не найден");
                        return;
                    }
                    string[] colors = color.color.Split(".");

                    // Фильтруем пустые строки
                    var filteredColors = colors.Where(c => !string.IsNullOrEmpty(c)).ToArray();

                    // Теперь безопасно использовать отфильтрованный массив для поиска цвета в словаре
                    var buttons = new InlineKeyboardMarkup(filteredColors.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c, $"4040{size}{ColorDictionary[c]}{id_product}") }).ToArray());
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите цвет нижней одежды \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Выберите цвет нижней одежды 👖\n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                }
                else if (define.category == 5 || define.category == 6)
                {
                    Product color = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                    if (color == null || string.IsNullOrEmpty(color.color))
                    {
                        await _botClient.SendTextMessageAsync(ChatId, $"Цвет не найден");
                        return;
                    }
                    string[] colors = color.color.Split(".");

                    // Фильтруем пустые строки
                    var filteredColors = colors.Where(c => !string.IsNullOrEmpty(c)).ToArray();

                    // Теперь безопасно использовать отфильтрованный массив для поиска цвета в словаре
                    var buttons = new InlineKeyboardMarkup(filteredColors.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c, $"4040{size}{ColorDictionary[c]}{id_product}") }).ToArray());
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите цвет обувь \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Выберите цвет обуви 👟👞👢\n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                }
                else if (define.category == 7)
                {
                    Product color = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                    if (color == null || string.IsNullOrEmpty(color.color))
                    {
                        await _botClient.SendTextMessageAsync(ChatId, $"Цвет не найден");
                        return;
                    }
                    string[] colors = color.color.Split(".");

                    // Фильтруем пустые строки
                    var filteredColors = colors.Where(c => !string.IsNullOrEmpty(c)).ToArray();

                    // Теперь безопасно использовать отфильтрованный массив для поиска цвета в словаре
                    var buttons = new InlineKeyboardMarkup(filteredColors.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c, $"4040{size}{ColorDictionary[c]}{id_product}") }).ToArray());
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите цвет одежды ребенка \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Выберите цвет одежды ребенка 👶\n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                }
                else if (define.category == 9)
                {
                    Product color = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                    if (color == null || string.IsNullOrEmpty(color.color))
                    {
                        await _botClient.SendTextMessageAsync(ChatId, $"Цвет не найден");
                        return;
                    }
                    string[] colors = color.color.Split(".");

                    // Фильтруем пустые строки
                    var filteredColors = colors.Where(c => !string.IsNullOrEmpty(c)).ToArray();

                    // Теперь безопасно использовать отфильтрованный массив для поиска цвета в словаре
                    var buttons = new InlineKeyboardMarkup(filteredColors.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c, $"4040{size}{ColorDictionary[c]}{id_product}") }).ToArray());
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите цвет строительную технику \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Выберите цвет строительную технику \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                }
                else if (define.category == 10)
                {
                    Product color = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                    if (color == null || string.IsNullOrEmpty(color.color))
                    {
                        await _botClient.SendTextMessageAsync(ChatId, $"Цвет не найден");
                        return;
                    }
                    string[] colors = color.color.Split(".");

                    // Фильтруем пустые строки
                    var filteredColors = colors.Where(c => !string.IsNullOrEmpty(c)).ToArray();

                    // Теперь безопасно использовать отфильтрованный массив для поиска цвета в словаре
                    var buttons = new InlineKeyboardMarkup(filteredColors.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c, $"4040{size}{ColorDictionary[c]}{id_product}") }).ToArray());
                    //await _botClient.SendTextMessageAsync(ChatId, $"Выберите цвет компьютерную технику \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                    await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Выберите цвет компьютерную технику \n🔹 Ваш товар: {color.name}", replyMarkup: buttons);
                }
            }
        }

        private async Task BuyChange(long ChatId, int MessageId, long Buy_Item)
        {
            Dictionary<int, string> ColorDictionary = new Dictionary<int, string>()
            {
            { 12, "Красный" },
            { 16, "Оранжевый" },
            { 18, "Желтый" },
            { 24, "Зеленый" },
            { 33, "Синий" },
            { 44, "Фиолетовый" },
            { 29, "Розовый" },
            { 52, "Коричневый" },
            { 61, "Черный" },
            { 73, "Белый" },
            { 98, "Серый" },
            { 99, "---" }
            };
            Console.WriteLine(Buy_Item);
            int size = int.Parse(Buy_Item.ToString().Substring(4, 2));
            int color = int.Parse(Buy_Item.ToString().Substring(6, 2));
            int id_product = int.Parse(Buy_Item.ToString().Substring(8));
            Console.WriteLine($"{size} {color} {id_product}");
            using (Context_Root db = new Context_Root())
            {
                Product info = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                Dictionary<int, string>? SizeDictionary = null;
                if (info.category == 5 || info.category == 6)
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                       { 10, "38" },
                       { 20, "39" },
                       { 40, "40" },
                       { 60, "41" },
                       { 80, "42" },
                       { 90, "43" },
                       { 99, "44" }
                    };
                }
                else if (info.category == 7)
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                       { 10, "0-2 месяцов" },
                       { 20, "2-4 месяцов" },
                       { 30, "4-6 месяцов" },
                       { 40, "6-8 месяцов" },
                       { 50, "8-10 месяцов" },
                       { 60, "10-12 месяцов" },
                       { 70, "1-1,5 годов" }
                    };
                }
                else if (info.category == 8 || info.category == 9 || info.category == 10 || info.category == 11)
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                       { 10, "---" },
                    };
                }
                else
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                      { 10, "S" },
                      { 20, "M" },
                      { 40, "L"},
                      { 60, "XL" },
                      { 80, "XXL"},
                      { 90, "XXXL" }
                    };
                }
                var buttons = new InlineKeyboardMarkup(new[]
                {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("✈️ Авиа доставка Худжанд.", $"1110{size}{color}{id_product}")
                },
                new[]
                {
                     InlineKeyboardButton.WithCallbackData("🚛 Авто доставка Худжанд.", $"2220{size}{color}{id_product}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("✈️ Авиа доставка Душанбе.", $"3330{size}{color}{id_product}")
                },
                new[]
				{
                    InlineKeyboardButton.WithCallbackData("🚛 Авто доставка Душанбе.", $"4440{size}{color}{id_product}")
                }
            });
                //await _botClient.SendTextMessageAsync(ChatId, $"Ваш товар \nЭто {info.name} \nРазмер {SizeDictionary[size]} \nЦвет {ColorDictionary[color]} \nЦена продукта {info.price} сомон \nУ нас есть два вида доставки это АВИА 6$ = 1кг и АВТО 2$ = 1кг", replyMarkup: buttons);
                await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Ваш товар 🚚📦📝🚶‍♂️\nЭто {info.name} 📦 \nРазмер: {SizeDictionary[size]} \nЦвет: {ColorDictionary[color]} \nЦена продукта: {info.price} сомон \nУ нас есть два вида доставки это АВИА 6$ 💸 = 1кг срок доставки 7 дней и АВТО 2$ 💵 = 1кг срок доставки 30 дней", replyMarkup: buttons);
            }
        }

        private async Task SendInvoiceAsync(long ChatId, int MessageId, long number)
        {
            Dictionary<int, string> SizeDictionary;
            Dictionary<int, string> ColorDictionary = new Dictionary<int, string>(){
            { 12, "Красный" },
            { 16, "Оранжевый" },
            { 18, "Желтый" },
            { 24, "Зеленый" },
            { 33, "Синий" },
            { 44, "Фиолетовый" },
            { 29, "Розовый" },
            { 52, "Коричневый" },
            { 61, "Черный" },
            { 73, "Белый" },
            { 98, "Серый" },
            { 99, "---" }};
            Dictionary<int, string> OrDictionary = new Dictionary<int, string>(){
            { 1110, "Авиа доставка Худжанд" },
            { 2220, "Авто доставка Худжанд" },
            { 3330, "Авиа доставка Душанбе" },
            { 4440, "Авто доставка Душанбе" }};
            int or = int.Parse(number.ToString().Substring(0, 4));
            int size = int.Parse(number.ToString().Substring(4, 2));
            int color = int.Parse(number.ToString().Substring(6, 2));
            int id_product = int.Parse(number.ToString().Substring(8));
            int rend = new Random().Next(1000, 9999);
            Console.WriteLine($"{or} {size} {color} {id_product} {rend} {ChatId}");
            using (Context_Root db = new Context_Root())
            {
                Product info = db.Products.Where(p => p.id_product == id_product).FirstOrDefault();
                Client person = db.Clients.Where(p => p.id == ChatId).FirstOrDefault();
                if (info.category == 5 || info.category == 6)
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                       { 10, "38" },
                       { 20, "39" },
                       { 40, "40"},
                       { 60, "41" },
                       { 80, "42"},
                       { 90, "43" },
                       { 99, "44"}
                    };
                }
                else if (info.category == 7)
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                       { 10, "0-2 месяцов" },
                       { 20, "2-4 месяцов" },
                       { 30, "4-6 месяцов" },
                       { 40, "6-8 месяцов" },
                       { 50, "8-10 месяцов" },
                       { 60, "10-12 месяцов" },
                       { 70, "1-1,5 годов" }
                    };
                }
                else if (info.category == 8 || info.category == 9)
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                       { 10, "---" },
                    };
                }
                else
                {
                    SizeDictionary = new Dictionary<int, string>()
                    {
                      { 10, "S" },
                      { 20, "M" },
                      { 40, "L"},
                      { 60, "XL" },
                      { 80, "XXL"},
                      { 90, "XXXL" }
                    };
                }
                decimal? price = info.price;
                DateTime now = DateTime.Now;
                Order add_order = new Order { id_order = rend, id_product = id_product, id_owner = ChatId, price = info.price, color = ColorDictionary[color], size = SizeDictionary[size], status = 2, description = $"{OrDictionary[or]}", databye = DateTime.Parse(now.ToString("d")) };
                Console.WriteLine(add_order);
                db.Add(add_order);
                db.SaveChanges();
                await _botClient.EditMessageTextAsync(ChatId, MessageId, $"Ваш товар в аброботке ⏳.\nЕсли у вас нету денег на счету пополните ее.\n> Для пополнения вашего счета необходимо перевести желаемую сумму на карту с номером DC 9762 0001 0877 6468 💳.\n> ВНИМАНИЕ! В поле 'Комментарий' обязательно укажите ваш уникальный ID: { person.id} 🆔.\n> Это необходимо для идентификации вашего платежа и корректного зачисления средств на ваш счет.Не указывайте никакую другую информацию в комментарии, кроме вашего ID!.\n/-/-/-/-/-/-/-/-/-/-/-/-/-/-/\nДля вашего удобства доступна услуга оплаты после доставки. Мы выкупаем товар, доставляем его по указанному вами адресу, и вы оплачиваете заказ после получения и проверки товара. Для оформления заказа с оплатой после доставки необходимо связаться с администратором.\n/-/-/-/-/-/-/-/-/-/-/-/-/-/-/\nНомер админа 917703754 или 781058181.\nЦена продукта {info.price} сомон 💳💲");
            }
        }
        private async Task SendStartMenu(long chatId)
        {
            var buttons = new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Верхняя зимняя", "1"),
                    InlineKeyboardButton.WithCallbackData("Верхняя весенняя", "2"),
                },
                new[]
                {
                     InlineKeyboardButton.WithCallbackData("Нижняя зимняя", "3"),
                    InlineKeyboardButton.WithCallbackData("Нижняя весенняя", "4")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Обувь зимняя", "5"),
                    InlineKeyboardButton.WithCallbackData("Обувь весенняя", "6")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Детская одежда", "7")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Разное", "8"),
                    InlineKeyboardButton.WithCallbackData("Техника", "9")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Все для строительства", "10")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Уход за собой", "11"),
                    //InlineKeyboardButton.WithCallbackData("Диски для авто", "12")
                },
            });
            await _botClient.SendTextMessageAsync(chatId, "Выберите категорию товаров:", replyMarkup: buttons);
        }
        private async Task<bool> subscribe(Update update)
        {
            if(update.Type == UpdateType.Message)
			{
                // mess = update.Message.Chat.Id;
                if (update.Message.Contact != null)
                {
                    var phoneNumber = update.Message.Contact.PhoneNumber;
                    string string_number = phoneNumber.ToString();
                    string trimmedNumber = string_number.Replace("+992", "");
                    long num = long.Parse(trimmedNumber);
                    using (Context_Root db = new Context_Root())
                    {
                        Client add = new Client { name = update.Message.Contact.FirstName, id = update.Message.From.Id, number = num };
                        db.Add(add);
                        db.SaveChanges();
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if(update.Type == UpdateType.CallbackQuery)
			{
                //mess = update.CallbackQuery.Message.Chat.Id;
                if (update.CallbackQuery.Message.Contact != null)
                {
                    var phoneNumber = update.CallbackQuery.Message.Contact.PhoneNumber;
                    string string_number = phoneNumber.ToString();
                    string trimmedNumber = string_number.Replace("+992", "");
                    long num = long.Parse(trimmedNumber);
                    using (Context_Root db = new Context_Root())
                    {
                        Client add = new Client { name = update.CallbackQuery.Message.Contact.FirstName, id = update.CallbackQuery.Message.From.Id, number = num };
                        db.Add(add);
                        db.SaveChanges();
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            { return false; }
        }

        private async Task Spider2(int invoce)
        {
            using (Context_Root db = new Context_Root())
            {
                var Chat = db.Orders.Where(p => p.status == 5 && p.invoice == invoce);
                foreach (Order order in Chat)
                {
                    Product prod = db.Products.Where(p => p.id_product == order.id_product).FirstOrDefault();
                    await _botClient.SendTextMessageAsync(order.id_owner, $"Ваш товар в Худжанде\nЭТО {prod.name}\n{order.description}");
                    order.status = 10;
                    db.SaveChanges();
                }
            }
        }
        private async Task Spider3(int invoce)
        {
            using (Context_Root db = new Context_Root())
            {
                var Chat = db.Orders.Where(p => p.status == 6 && p.invoice == invoce);
                foreach (Order order in Chat)
                {
                    Product prod = db.Products.Where(p => p.id_product == order.id_product).FirstOrDefault();
                    await _botClient.SendTextMessageAsync(order.id_owner, $"Ваш товар в Душанбе\nЭТО {prod.name}\n{order.description}");
                    order.status = 12;
                    db.SaveChanges();
                }
            }
        }
        private async Task Spider4()
        {
            using(var db = new Context_Root())
			{
                var ro = db.Clients.Where(p => p.admin_id != 2);
                foreach(Client ds in ro)
				{
                    await _botClient.SendTextMessageAsync(ds.id, "Здравствуйте! 👋 Ищете что-то особенное? 🤔 Сегодня отличный день, чтобы найти то, что вы давно хотели! 💖🎁");
				}
			}
        }
        private async Task Spider()
		{
            using(Context_Root db = new Context_Root())
			{
                var Chat = db.Orders.Where(p => p.status == 8);
                foreach(Order order in Chat)
				{
                    string directoryPath = "D:\\roottoor\\Picture\\";
                    string searchTerm = $"{order.id_product}";
                    // Part of the file name you want to find
                    var photoPaths = Directory.EnumerateFiles(directoryPath, "*.*")
                        // Search all files
                        .Where(file => Path.GetFileNameWithoutExtension(file).ToLower().Contains(searchTerm.ToLower()))
                        // Filter by file name
                        .Select(file => Path.GetFullPath(file))
                        // Get full path of the file
                        .ToArray();
                    // Convert to array 

                    // Создаем список медиафайлов
                    var mediaGroup = new List<IAlbumInputMedia>();

                    // Добавляем каждое фото в группу медиафайлов
                    foreach (var photoPath in photoPaths)
                    {
                        mediaGroup.Add(new InputMediaPhoto(new InputMedia(System.IO.File.OpenRead(photoPath), System.IO.Path.GetFileName(photoPath)))
                        {
                            Caption = $"Фото: {System.IO.Path.GetFileNameWithoutExtension(photoPath)}"
                        });
                    }
                    // Отправляем группу медиафайлов
                    var message = await _botClient.SendMediaGroupAsync(order.id_owner, mediaGroup);

                    await _botClient.SendTextMessageAsync(order.id_owner, $"У вас не достаточно денег на счете чтобы купить товар. Пополните счет по номеру карте DC 9762000108776468 а в комментариях напишите ваш ID {order.id_owner}");
                    db.SaveChanges();
				}
			}
        }
        private Task ErrorHandler(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine(exception.Message);
            return Task.CompletedTask;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var botHandler = new BotHandler("7913021789:AAG04yoP8cELCUezLLws2nf5S58QK0pQQwc"); // Replace with your bot token
            botHandler.StartReceivingUpdatesAsync().Wait();
        }
    }
}