using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;


namespace Calculator
{
    public partial class Calculator : Form
    {

        // Global Variables

        double firstOperand = 0;
        string operation = "";
        double secondOperand = 0;

        bool calcFinished = false;


        public Calculator()
        {
            InitializeComponent();
        }

        private void Calculator_Load(object sender, EventArgs e)
        {
            
        }


        // Methods

            private void btnNumbers_Click(object sender, EventArgs e)
            {

                // Converte o Sender Para Button e Identifica Qual Botão Foi Clicado.

                Button btn = (Button)sender;


                // Resetando o Valor do Label, Se a Conta Anterior Terminou.

                if (calcFinished)
                {
                    lblResult.Text = "0";
                    calcFinished = false;
                }


                // Limitando a Quantidade de Caracteres.

                if (lblResult.Text.Length < 16)
                {
                    // Verificando o Valor do Label.

                    if (lblResult.Text == "0")
                    {
                        lblResult.Text = btn.Text;
                    }
                    else
                    {
                        lblResult.Text += btn.Text;
                    }

                }

            }

            private void btnOperations_Click(object sender, EventArgs e)
            {

                Button btn = (Button)sender;
                firstOperand = double.Parse(lblResult.Text); // Armazena o Primeiro Número.
                operation = btn.Text; // Armazena o Operador Escolhido.
                lblResult.Text = "0"; // Limpa a Entrada Para o Próximo Número.

            }

            private void btnUnaryOperations_Click(object sender, EventArgs e)
            {

                Button btn = (Button)sender;
                double number = double.Parse(lblResult.Text);

               if (btn.Text == "%")
               {
                    lblResult.Text = (number / 100).ToString(); // Converte Para Porcentagem.
               }
               else if (btn.Text == "⅟x")
               {
                    if (number != 0) { 
                        lblResult.Text = (1 / number).ToString();
                    }
                    else
                    {
                        lblResult.Text = "Error"; // Divisão Por Zero Não Existe.
                    }    
               }
               else if (btn.Text == "±")
               {
                    lblResult.Text = (-number).ToString();
               }
               else if (btn.Text == "√x")
               {
                    if (number >= 0) 
                    {
                        lblResult.Text = Math.Sqrt(number).ToString();
                    }
                    else 
                    {
                        lblResult.Text = "Error"; // Raiz Quadrada de Número Negativo Não é Real.
                    }
               }
               else if (btn.Text == "x²")
               {
                    lblResult.Text = Math.Pow(number, 2).ToString();
               }

            }

            private void AdjustFontLabel()
            {
                using (Graphics graphics = lblResult.CreateGraphics())
                {
                    SizeF textSize = graphics.MeasureString(lblResult.Text, lblResult.Font);

                    // Se o Texto Ultrapassar o Tamanho do Panel, Reduz a Fonte.

                    if (textSize.Width > calculatorDisplay.Width - 10 && lblResult.Font.Size > 10)
                    {
                        lblResult.Font = new Font(lblResult.Font.FontFamily, lblResult.Font.Size - 4);
                    }
                }
            }


            private void lblResult_TextChanged(object sender, EventArgs e)
            {
                AdjustFontLabel(); // Sempre Que o Texto Muda, Ajusta a Fonte.
            }


        // Number Buttons

            private void btnZero_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnOne_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnTwo_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnThree_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnFour_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnFive_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnSix_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnSeven_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnEight_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }

            private void btnNine_Click(object sender, EventArgs e)
            {
                btnNumbers_Click(sender, e);
            }


        // Operation Buttons

            private void btnAddition_Click(object sender, EventArgs e)
            {
                btnOperations_Click(sender, e);
            }

            private void btnSubtraction_Click(object sender, EventArgs e)
            {
                btnOperations_Click(sender, e);
            }

            private void btnMultiplication_Click(object sender, EventArgs e)
            {
                btnOperations_Click(sender, e);
            }

            private void btnDivision_Click(object sender, EventArgs e)
            {
                btnOperations_Click(sender, e);
            }

            private void btnPercentage_Click(object sender, EventArgs e)
            {
                btnUnaryOperations_Click(sender, e);
            }

            private void btnPotentiation_Click(object sender, EventArgs e)
            {
                btnUnaryOperations_Click(sender, e);
            }

            private void btnSquareRoot_Click(object sender, EventArgs e)
            {
                btnUnaryOperations_Click(sender, e);
            }

            private void btnFraction_Click(object sender, EventArgs e)
            {
                btnUnaryOperations_Click(sender, e);
            }

            private void btnNegation_Click(object sender, EventArgs e)
            {
                btnUnaryOperations_Click(sender, e);
            }


        // Special Buttons

            private void btnEqual_Click(object sender, EventArgs e)
            {

                // Armazena o Segundo Número.

                secondOperand = double.Parse(lblResult.Text);


                if (operation == "+")
                {
                    lblResult.Text = (firstOperand + secondOperand).ToString();
                }
                else if (operation == "-")
                {
                    lblResult.Text = (firstOperand - secondOperand).ToString();
                }
                else if (operation == "x")
                {
                    lblResult.Text = (firstOperand * secondOperand).ToString();
                }
                else if (operation == "/")
                {
                    if (secondOperand != 0)
                    {
                        lblResult.Text = (firstOperand / secondOperand).ToString();
                    }
                    else
                    {
                        lblResult.Text = "Error"; // Protege Contra Divisão Por Zero.
                    }
                }
                else if (operation == "x²")
                {
                    lblResult.Text = Math.Pow(firstOperand, secondOperand).ToString();
                }


                // Marca Que a Conta Foi Finalizada.

                    calcFinished = true;
            }

            private void btnErase_Click(object sender, EventArgs e)
            {
                if (lblResult.Text.Length > 1)
                {
                    lblResult.Text = lblResult.Text.Substring(0, lblResult.Text.Length - 1); // Apaga o Último Dígito.
            }
                else
                {
                    lblResult.Text = "0";
                }
            }

            private void btnDecimal_Click(object sender, EventArgs e)
            {
                if (!lblResult.Text.Contains("."))
                {
                    lblResult.Text += "."; // Adiciona Ponto Decimal.
            }
            }

            private void btnClear_Click(object sender, EventArgs e)
            {
                lblResult.Text = "0";
                firstOperand = 0;
                secondOperand = 0;
                operation = "";
            }

            private void btnCancelEntry_Click(object sender, EventArgs e)
            {
                lblResult.Text = "0";
            }

    }


}