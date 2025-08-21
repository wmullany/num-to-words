using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using numbers_to_words.Models;

namespace numbers_to_words.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // POST: Math
    [HttpPost]
    public IActionResult Index(double number)
    {
        // Double the number
        string result = DollarsToWords(number);

        // Pass it to the view
        ViewBag.Result = result;

        // Redisplay the view with the result
        return View();
    }

    public IActionResult Help()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    /**
      * Converts an integer to its worded form
      * This method is called twice, for the dollars and cents portion
      * Supports numbers up to magnitude of millions
      */
    static string NumberToWords(int number)
    {
        

        string words = "";

        // Handle 0 input 
        if (number == 0)
        {
            return "ZERO";
        }

        // Extract millions component of number
        if (number >= 1000000)
        {
            int millions = number / 1000000;
            words += ProcessDigits(millions) + " MILLION";
            number %= 1000000;

            if (number > 0)
            {
                words += " ";
            }
        }

        // Extract thousands component of number
        if (number >= 1000)
        {
            int thous = number / 1000;
            words += ProcessDigits(thous) + " THOUSAND";
            number %= 1000;

            if (number > 0)
            {
                words += " ";
            }
        }
        // Extract the rest of the hundreds and below
        if (number > 0)
        {
          words += ProcessDigits(number);
        }

        return words;
    }

    static string ProcessDigits(int number)
    {
        string digits = "";
        

        // Array for numbers 0–19
        string[] Ones =
        {
            "", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX",
            "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE",
            "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN",
            "SEVENTEEN", "EIGHTEEN", "NINETEEN"
        };

        // Array for the "tens" multiples: 20, 30, 40, etc.
        string[] Tens =
        {
            "", "", "TWENTY", "THIRTY", "FORTY", "FIFTY",
            "SIXTY", "SEVENTY", "EIGHTY", "NINETY"
        };

        if (number >= 100)
        {
            digits += Ones[number / 100] + " HUNDRED";
            number %= 100;

            if (number > 0)
            {
                digits += " " + "AND "; 
            }
        }
        if (number >= 20)
        {
            digits += Tens[number / 10];
            number %= 10;

            if (number > 0)
            {
                digits += " " + Ones[number];
            }

        }
        else if (number > 0)
        {
            digits += Ones[number];
        }

        return digits;
    }

    static string DollarsToWords(double amount)
    {
        amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);

        // Extract dollars portion
        int dollars = (int)Math.Floor(amount);

        if (dollars > 999999999)
        {
            return "Number too Large, please enter a number less than 1,000,000,000";
        }
        else if (dollars < 0)
        {
            return "Negative numbers not supported, please enter a non-negative number"; 
        }

            // Extract cents - might get something funny here not sure
            int cents = (int)Math.Round((amount - dollars) * 100, 0, MidpointRounding.AwayFromZero);
        // If the cents round to 100 accidentally, do this later

        string dollarword = NumberToWords(dollars);

        if (dollars == 1)
        {
            dollarword += " DOLLAR";
        }
        else
        {
            dollarword += " DOLLARS";
        }

        string centword = NumberToWords(cents);

        if (cents == 1)
        {
            centword += " CENT";
        }
        else
        {
            centword += " CENTS";
        }

        return dollarword + " AND " + centword; 
    }
} 
