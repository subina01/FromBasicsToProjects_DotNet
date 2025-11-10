namespace CalculatorApp;

public partial class CalculatorForm : Form
{
    private double currentValue = 0;
    private double storedValue = 0;
    private string currentOperation = "";
    private bool isNewEntry = true;
    private string expression = "";


    public CalculatorForm()
    {
        InitializeComponent();
        AttachEventHandlers();
    }

    private void AttachEventHandlers()
    {
        txtDisplay.Text = "0";
        btnZero.Click += NumberButton_Click;
        btn1.Click += NumberButton_Click;
        btn2.Click += NumberButton_Click;
        btn3.Click += NumberButton_Click;
        btn4.Click += NumberButton_Click;
        btn5.Click += NumberButton_Click;
        btn6.Click += NumberButton_Click;
        btn7.Click += NumberButton_Click;
        btn8.Click += NumberButton_Click;
        btn9.Click += NumberButton_Click;

        btnAdd.Click += OperatorButton_Click;
        btnSubtract.Click += OperatorButton_Click;
        btnMultiply.Click += OperatorButton_Click;
        btnDivide.Click += OperatorButton_Click;

        btnDecimal.Click += DecimalButton_Click;
        btnequals.Click += EqualsButton_Click;
        btnClear.Click += ClearButton_Click;
        btnBackspace.Click += BackspaceButton_Click;
    }

    private void NumberButton_Click(object? sender, EventArgs e)
    {
        Button btn = (Button)sender!;
        string number = btn.Text;

        if (isNewEntry || txtDisplay.Text == "0")
        {
            txtDisplay.Text = number;
            isNewEntry = false;

            if (expression.EndsWith(" "))
            {
                expression += number;
            }
            else
            {
                expression = number;
            }
        }
        else
        {
            if (txtDisplay.Text.Length < 9)
            {
                txtDisplay.Text += number;
                expression += number;
            }
        }
    }
    private void OperatorButton_Click(object? sender, EventArgs e)
    {
        Button btn = (Button)sender!;
        string newOperator = btn.Text;

        string displayText = txtDisplay.Text;

        if (currentOperation != "" && !isNewEntry)
        {
            currentValue = double.Parse(displayText);
            CalculateResult();
            expression = FormatResult(storedValue).ToString();
        }
        else if (displayText.Contains("="))
        {
            string[] parts = displayText.Split('=');
            storedValue = double.Parse(parts[1].Trim());
            expression = FormatResult(storedValue).ToString();
        }
        else if (double.TryParse(displayText, out double parsedValue))
        {
            storedValue = parsedValue;
            expression = FormatResult(storedValue).ToString();
        }

        currentOperation = newOperator;
        isNewEntry = true;

        if (!expression.EndsWith(" "))
        {
            expression += " " + currentOperation + " ";
        }
        else
        {
            expression = expression.Substring(0, expression.Length - 3) + " " + currentOperation + " ";
        }

        txtDisplay.Text = expression;
    }
    private void DecimalButton_Click(object? sender, EventArgs e)
    {
        if (isNewEntry)
        {
            txtDisplay.Text = "0.";
            isNewEntry = false;
        }
        else if (!txtDisplay.Text.Contains("."))
        {
            txtDisplay.Text += ".";
        }
    }
    private void EqualsButton_Click(object? sender, EventArgs e)
    {
        if (currentOperation != "" && !isNewEntry)
        {
            currentValue = double.Parse(txtDisplay.Text);

            string fullExpression = expression;
            CalculateResult();

            string resultText = txtDisplay.Text;

            expression = resultText;
            storedValue = double.Parse(resultText);
            isNewEntry = true;
            currentOperation = "";
            txtDisplay.Text = fullExpression + " = " + resultText;
        }
    }
    private void ClearButton_Click(object? sender, EventArgs e)
    {
        txtDisplay.Text = "0";
        currentValue = 0;
        storedValue = 0;
        currentOperation = "";
        isNewEntry = true;
        expression = "";
    }
    private void BackspaceButton_Click(object? sender, EventArgs e)
    {
        if (isNewEntry && currentOperation != "")
        {
            if (expression.EndsWith(" " + currentOperation + " "))
            {
                expression = expression.Substring(0, expression.Length - (currentOperation.Length + 2)); // remove " +op+space"
            }

            currentOperation = "";
            isNewEntry = false;
            txtDisplay.Text = storedValue.ToString();
        }
        else if (!isNewEntry && txtDisplay.Text.Length > 0)
        {
            txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);

            if (txtDisplay.Text == "")
            {
                txtDisplay.Text = "0";
                isNewEntry = true;
            }
        }
    }
    private void CalculateResult()
    {
        currentValue = double.Parse(txtDisplay.Text);
        double result = 0;
        try
        {
            result = currentOperation switch
            {
                "+" => storedValue + currentValue,
                "-" => storedValue - currentValue,
                "*" => storedValue * currentValue,
                "/" => currentValue != 0 ? storedValue / currentValue : throw new DivideByZeroException(),
                _ => throw new InvalidOperationException("Unknown operation")
            };
        }
        catch (DivideByZeroException)
        {
            MessageBox.Show("Division by zero is not allowed!", "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        string resultText = FormatResult(result);

        txtDisplay.Text = resultText;
        storedValue = result;
        isNewEntry = true;
    }

    private string FormatResult(double result)
    {
        string resultText = result.ToString();
        if (result % 1 == 0)
        {
            resultText = ((long)result).ToString();
        }
        else
        {
            resultText = result.ToString("0.######");
        }
        if (resultText.Length > 9)
        {
            resultText = result.ToString("0.##E+0");
        }

        return resultText;
    }
}