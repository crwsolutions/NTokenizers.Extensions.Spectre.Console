namespace NTokenizers.Extensions.Spectre.Console.ShowCase.Markdown;

internal static class MarkdownExample
{
    internal static string GetSampleText() =>
        """"
        ## Text
        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.

        # h1 Heading
        ## h2 Heading
        ### h3 Heading
        #### h4 Heading
        ##### h5 Heading
        ###### h6 Heading

        ## Horizontal Rules
        ---
        ***

        ## Emphasis

        **This is bold text**
        __This is bold text__
        *This is italic text*
        _This is italic text_
        ***This is bold italic text***
        ~~Strikethrough~~

        ## Blockquotes

        > Blockquotes can also be nested...

        Lists work inside a blockquote:

        > + First quoted item
        > + Second quoted item
        >   with a continuation line

        And tables too:

        > | Option | Description |
        > | ------ | ----------- |
        > | data   | path to data files to supply the data that will be passed into templates. |
        > | engine | engine to be used for processing templates. Handlebars is the default. |

        ## Lists

        Unordered
        + Create a list by starting a line with `+`, `-`, or `*`
        + Sub-lists are made by indenting 2 spaces:
          - Marker character change forces new list start:
            * Ac tristique libero volutpat at
            + Facilisis in pretium nisl aliquet
            - Nulla volutpat aliquam velit
        + Very easy!

        Ordered
        1. Lorem ipsum dolor sit amet
        2. Consectetur adipiscing elit
           1. Integer molestie lorem at massa

        1. You can use sequential numbers...
        1. ...or keep all the numbers as `1.`

        Start numbering with offset:

        57. foo
        1. bar

        ## Code
        Inline `code`

        Block code "fences"

        ```
        Some long Sample text can be found here...
        ```

        ```console
        C:\Users\username> ping google.com
        ```

        Syntax highlighting

        ```js
        var foo = function (bar) {
          return bar++;
        };

        console.log(foo(5));
        ```

        ```csharp
        using System;

        // Main method
        public readonly record struct class Program {
            public static void Main() {
                Console.WriteLine("Hello, World!");
            }
        }
        ```

        ```json
        {
            "glossary": {
                "title": "example glossary",
                "GlossDiv": {
                    "title": "S",
                    "GlossList": {
                        "GlossEntry": {
                            "ID": "SGML",
                            "Abbrev": "ISO 8879:1986",
                            "GlossDef": {
                                "para": "A meta-markup language, used to create markup languages such as DocBook.",
                                "GlossSeeAlso": ["GML", "XML"]
                            },
                            "GlossSee": "markup"
                        }
                    }
                }
            }
        }
        ```

        ```javascript
        // Single-line comment: Declare variables
        const message = "Hello, \"world\"!"; // Escaped double quotes
        let age = 25; // Dynamic variable
        var isActive = true; // Boolean value

        /*
        Multi-line comment:
        This block showcases variable declaration,
        string manipulation, and escaping characters.
        */
        const multiLineString = `This is a multiline
        string with embedded \`special characters\`.`;

        function greet(name) {
            // String with single quotes and escaping
            const greeting = 'Hi, \'${name}\'!';
            return greeting;
        }

        // Control structure: if-else statement
        if (isActive && age > 18) {
            console.log(message);
            console.log(greet("Alice"));
        } else {
            console.warn('Inactive or age is below threshold.');
        }

        // Loop structure: for loop
        for (let i = 0; i < 5; i++) {
            console.log(`Count: ${i}`);
        }

        // Array and map
        const numbers = [1, 2, 3, 4, 5];
        const squared = numbers.map(num => num ** 2);
        ```

        ```xml
         <?xml version="1.0"?>
         <glossary>
           <title>example glossary</title>
           <GlossDiv><title>S</title>
           <GlossList>
            <!-- GlossEntry -->
            <GlossEntry ID="SGML">
             <Acronym>SGML</Acronym>
             <Abbrev>ISO 8879:1986</Abbrev>
             <GlossDef>
              <para>A meta-markup language, used to create markup languages such as DocBook.</para>
              <GlossSeeAlso OtherTerm="XML" >
              <![CDATA[This is CDATA content.]]>
             </GlossDef>
             <GlossSee OtherTerm="markup"/>
            </GlossEntry>
           </GlossList>
          </GlossDiv>
         </glossary>
        ```

        ```css
         /* Complex CSS with strings, urls, and mixed quotes */
        @media screen and (max-width: 768px) and (orientation: "portrait") {
            :root {
                --font-name: "Open Sans";
                --icon-path: url('/assets/icons/ui/icon\'s-set.svg');
                --label-text: 'Click "Here"';
            }
            .header::before {
                content: "Welcome to \"My Site\"";
                font-family: var(--font-name), 'Segoe UI', sans-serif;
                background-image: url("https://example.com/images/bg(\"dark\").png");
                padding: calc(1rem + 2px);
            }
        }
        ```

        ```yaml
        # Block Sequence
        fruits:
            - apple
            - banana
            - cherry
        
        # Flow Sequence
        numbers: [1, 2, 3, 4]
        
        # Flow Mapping
        employee: { name: "Bob", position: "Developer" }
        ```

        ```toml
        title = "My App"
        active = true
        count = [42, 43, 44]
        ```

        ```html
        <!DOCTYPE html>
        <html>
        <head>
            <style>
                body { font-family: Arial, sans-serif; }
                .container { max-width: 600px; margin: 0 auto; }
                button { padding: 10px 15px; background: #007bff; color: white; }
            </style>
        </head>
        <body>
            <div class="container">
                <h1>Hello World</h1>
                <p>This is a sample HTML page.</p>
                <button onclick="alert('Clicked!')">Click Me</button>
            </div>
            <script>
                document.addEventListener('DOMContentLoaded', () => {
                    console.log('Page loaded');
                });
            </script>
        </body>
        </html>
        ```

        ```sql
        -- Create a table with various data types and constraints
        CREATE TABLE Employees (
            EmployeeID INT PRIMARY KEY,
            FirstName NVARCHAR(50) NOT NULL,
            LastName NVARCHAR(50) NOT NULL,
            Position NVARCHAR(50),
            Department NVARCHAR(50),
            Salary DECIMAL(10, 2),
            HireDate DATE DEFAULT GETDATE(),
            Active BIT DEFAULT 1
        );

        -- Insert sample data into the Employees table
        INSERT INTO Employees (EmployeeID, FirstName, LastName, Position, Department, Salary)
        VALUES
        (1, 'Alice', 'Smith', 'Software Engineer', 'IT', 75000.00),
        (2, 'Bob', 'Johnson', 'Data Scientist', 'Analytics', 82000.50),
        (3, 'Charlie', 'Williams', 'Product Manager', 'Marketing', 91000.25);
        ```

        ```c
        #include <stdio.h>

        // Hello World in C
        int main() {
            printf("Hello, World!\n");
            return 0;
        }
        ```

        ```cpp
        #include <iostream>

        // Hello World in C++
        int main() {
            std::cout << "Hello, World!" << std::endl;
            return 0;
        }
        ```

        ```go
        package main

        import "fmt"

        // Hello World in Go
        func main() {
            fmt.Println("Hello, World!")
        }
        ```

        ```java
        // Hello World in Java
        public class Main {
            public static void main(String[] args) {
                System.out.println("Hello, World!");
            }
        }
        ```

        ```kotlin
        // Hello World in Kotlin
        fun main() {
            println("Hello, World!")
        }
        ```

        ```python
        # Hello World in Python
        def main():
            print("Hello, World!")

        if __name__ == "__main__":
            main()
        ```

        ```rust
        // Hello World in Rust
        fn main() {
            println!("Hello, World!");
        }
        ```

        ```swift
        // Hello World in Swift
        import Foundation

        print("Hello, World!")
        ```

        ## Tables

        | **Option** | **Description** |
        | ------ | ----------- |
        | data   | path to data files to supply the data that will be passed into templates. |
        | engine | engine to be used for processing templates. Handlebars is the default. |
        | ext    | extension to be used for dest files. |

        Right aligned columns

        | Option | Description |
        | ------:| -----------:|
        | data   | path to data files to supply the data that will be passed into templates. |
        | engine | engine to be used for processing templates. Handlebars is the default. |
        | ext    | extension to be used for dest files. |


        ## Links
        [link text](http://dev.nodeca.com)
        [link with title](http://nodeca.github.io/pica/demo/ "title text!")
        [](http://financeplannerapp.com)

        ## Typographic replacements
        Enable typographer option to see result.
        
        (c) (C) (r) (R) (tm) (TM) (p) (P) +-
        
        test.. test... test..... test?..... test!....
        
        !!!!!! ???? ,,  -- ---
        
        "Smartypants, double quotes" and 'single quotes'

        ## Images
        ![Minion](https://octodex.github.com/images/minion.png)
        ![Stormtroopocat](https://octodex.github.com/images/stormtroopocat.jpg "The Stormtroopocat")

        Like links, Images also have a footnote style syntax

        ![Alt text][id]

        With a reference later in the document defining the URL location:

        [id]: https://octodex.github.com/images/dojocat.jpg  "The Dojocat"

        ## Plugins
        The killer feature of `markdown-it` is very effective support of
        [syntax plugins](https://www.npmjs.org/browse/keyword/markdown-it-plugin).

        ### Emojies
        Classic markup: :1st_place_medal: :winking_face: :ok_hand: :crying_cat: :avocado: :rolling_on_the_floor_laughing: :alien:

        ### Sub and Sup script
        - 19^th^
        - H~2~O

        [Subscript](https://github.com/markdown-it/markdown-it-sub) / [Superscript](https://github.com/markdown-it/markdown-it-sup)

        ### ins
        ++Inserted text++

        [\<ins>](https://github.com/markdown-it/markdown-it-ins)

        ### mark
        ==Marked text==

        [\<mark>](https://github.com/markdown-it/markdown-it-mark)

        ### Footnotes
        Footnote 1 link[^first].

        Footnote 2 link[^second].

        Inline footnote^[Text of inline footnote] definition.

        Duplicated footnote reference[^second].

        [^first]: Footnote **can have markup** and `code`.

        [^second]: Footnote text that spans
            multiple lines with a soft break.

        A definition holds full block content, lists included:

        [^list]: A definition with a list:
            + alpha
            + beta

        [Footnotes](https://github.com/markdown-it/markdown-it-footnote)

        ### Definition lists

        Term 1

        :   Definition 1
        with lazy continuation.

        Term 2 with *inline markup*

        :   Definition 2

                { some code, part of Definition 2 }

            Third paragraph of definition 2.

        _Compact style:_

        Term 1
        ~ Definition 1

        Term 2
        ~ Definition 2a
        ~ Definition 2b

        [Definition lists](https://github.com/markdown-it/markdown-it-deflist)

        ### Abbreviations

        This is HTML abbreviation example.

        It converts "HTML", but keep intact partial entries like "xxxHTMLyyy" and so on.

        \*[HTML]: Hyper Text Markup Language

        [Abbreviations](https://github.com/markdown-it/markdown-it-abbr)

        ### Custom containers

        ::: warning
        *here be dragons*
        :::
        
        [Custom containers](https://github.com/markdown-it/markdown-it-container)

        """";
}
