using System;
using System.Linq;

static string Slug(string title) =>
    string.Join("-", new string(title.Where(c => char.IsLetterOrDigit(c) || c == ' ').ToArray())
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();

if (Slug("A short title") != "a-short-title")
    throw new Exception("Each word in the title should be separated by one dash");

if (Slug("Hello, World!") != "hello-world")
    throw new Exception("Punctuation should be removed from the title");

Console.WriteLine("Slug checks passed");
