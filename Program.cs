using System;

static string Slug(string title) =>
    string.Join("-", title.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();

if (Slug("A short title") != "a-short-title")
    throw new Exception("Each word in the title should be separated by one dash");

Console.WriteLine("Slug checks passed");
