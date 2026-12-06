public static class LineUp
{
    public static string Format(string name, int number)
    {
        string suffix = "th";

        if (number % 100 != 11 && number % 100 != 12 && number % 100 != 13) {
            if (number % 10 == 1) suffix = "st";
            else if (number % 10 == 2) suffix = "nd";
            else if (number % 10 == 3) suffix = "rd";
        }

        return $"{name}, you are the {number}{suffix} customer we serve today. Thank you!";
    }
}
