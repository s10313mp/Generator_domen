namespace Generator.Templates
{
    public class CssTemplate
    {
        public static string Generate() =>
@"/* RESET */
* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

/* BODY */
body {
    font-family: Arial, sans-serif;
    line-height: 1.6;
}

/* LAYOUT */
header, footer {
    background: #333;
    color: white;
    padding: 1rem;
}

main {
    padding: 1rem;
}";
    }
}
