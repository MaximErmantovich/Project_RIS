# ConsoleApp - Банковские депозиты

Консольное приложение для управления банковскими депозитами с использованием ООП, LINQ и XML.

## 📋 Функциональность

### Основные операции
- 📊 Загрузка данных депозитов из XML
- 💰 Открытие и закрытие депозитных счетов
- 📈 Расчет и капитализация процентов
- 💵 Пополнение счетов и снятие процентов
- 📊 Генерация отчетов в различных форматах

### Отчеты
- `statement.txt` - детальная выписка по операциям
- `summary.csv` - сводка по доходам и балансам
- `deposits_report.xml` - XML отчет со статистикой

## 🛠 Технологии

- **C#** (.NET 6+)
- **ООП** (наследование, полиморфизм, инкапсуляция)
- **LINQ** (фильтрация, проекции, агрегации, группировки)
- **XML** (LINQ to XML для чтения/записи)
- **Делегаты и события**
- **Методы расширения**

## 🏗 Структура проекта
ConsoleApp/
├── Program.cs # Главная программа
├── Models/
│ ├── BankAccount.cs # Наследник Deposit (банковский счет)
│ ├── Deposit.cs # Базовый класс депозита (partial)
│ ├── Transaction.cs # Модель транзакции
│ └── Enums/
│ └── TransactionType.cs # Типы операций
├── Services/
│ ├── DepositService.cs # Основная логика работы с депозитами
│ └── FileService.cs # Работа с файлами и логирование
├── Extensions/
│ └── DecimalExtensions.cs # Методы расширения для decimal
└── Data/
└── deposits.xml # Тестовые данные


## 🚀 Запуск приложения

### Предварительные требования
- .NET 6.0 или выше
- Visual Studio 2022 или VS Code

**Сборка проекта**

1. bash
git clone <URL-репозитория>
cd ConsoleApp
2. dotnet build
3. Запуск приложения
**Альтернативный запуск через Visual Studio**
Откройте ConsoleApp.sln
Нажмите F5 или Ctrl + F5
**📊 Пример входных данных (XML)**
Файл Data/deposits.xml содержит тестовые данные:
xml
<?xml version="1.0" encoding="utf-8"?>
<Deposits>
  <Deposit>
    <Id>1</Id>
    <Name>Стандартный депозит</Name>
    <Rate>5.5</Rate>
    <Capitalization>true</Capitalization>
    <MinAmount>10000</MinAmount>
  </Deposit>
  <Deposit>
    <Id>2</Id>
    <Name>Премиум депозит</Name>
    <Rate>7.2</Rate>
    <Capitalization>false</Capitalization>
    <MinAmount>50000</MinAmount>
  </Deposit>
  <!-- ... другие депозиты ... -->
</Deposits>
**📁 Форматы отчетов**
statement.txt
text
ВЫПИСКА ПО ОПЕРАЦИЯМ
====================
Депозит: Стандартный депозит (1)
2024-01-01 | Open       |  50,000.00₽ |  50,000.00₽ | Открытие счета
Депозит: Стандартный депозит (1)
2024-03-01 | Deposit    |  20,000.00₽ |  70,000.00₽ | Пополнение счета
**summary.csv**
DepositId;DepositName;TotalIncome;IsActive;CurrentBalance
1;Стандартный депозит;1250.50;True;71250.50
2;Премиум депозит;0;False;0
   
