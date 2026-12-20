import java.util.Locale;

class Check {
    static String slug(String title) {
        return title.trim().toLowerCase(Locale.ROOT).replaceAll("\\s+", "-");
    }

    public static void main(String[] args) {
        if (!slug("A short title").equals("a-short-title")) {
            throw new AssertionError("Each word in the title should be separated by one dash");
        }
        System.out.println("Slug checks passed");
    }
}
