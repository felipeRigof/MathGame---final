namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        int difficulty = 0;
        int questaoAtual = 0;
        int pontuacao = 0;

        int tempoRestante = 30;
        IDispatcherTimer? timer;

        float fR = 0.0f;
        int iAcertouCount = 0;
        int iErrouCount = 0;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            timer?.Stop();

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch
            {
                await DisplayAlertAsync(
                    "ERRO",
                    "Digite um número válido!",
                    "OK");

                timer?.Start();
                return;
            }

            if (fResult == fR)
            {
                iAcertouCount++;
                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                imR.Source = "win.png";

                if (difficulty == 10)
                {
                    pontuacao += 10;
                }
                else if (difficulty == 50)
                {
                    pontuacao += 20;
                }
                else if (difficulty == 100)
                {
                    pontuacao += 30;
                }

                //bônus por velocidade

                if (tempoRestante >= 20)
                {
                    pontuacao += 10;
                }
                else if (tempoRestante >= 10)
                {
                    pontuacao += 5;
                }
                else
                {
                    pontuacao += 2;
                }

                lbPontuacao.Text = $"Pontuação: {pontuacao}";

            }
            else
            {
                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";
            }

            await Task.Delay(2000);

            imR.Source = "question.png";

            ProximaQuestao();
        }

        public void GerarJogo()
        {
            iLB1 = rand.Next(1, difficulty + 1);
            iLB2 = rand.Next(1, 5);
            iLB3 = rand.Next(1, difficulty + 1);

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = iLB1 + iLB3;
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = iLB1 - iLB3;
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = iLB1 * iLB3;
                    lb2.Text = "*";
                    break;

                case 4:
                    fR = Convert.ToSingle(iLB1) / Convert.ToSingle(iLB3);
                    lb2.Text = "÷";
                    break;
            }

            txR.Text = "";
        }

        private void defineDificuldade()
        {
            if (pickerDificuldade.SelectedIndex == 0)
            {
                difficulty = 10;
            }
            else if (pickerDificuldade.SelectedIndex == 1)
            {
                difficulty = 50;
            }
            else if (pickerDificuldade.SelectedIndex == 2)
            {
                difficulty = 100;
            }
        }

        private void btStart_Clicked(object sender, EventArgs e)
        {
            defineDificuldade();

            questaoAtual = 1;
            pontuacao = 0;

            lbPontuacao.Text = "Pontuação: 0";
            lbProgresso.Text = $"Questão {questaoAtual} de 10";

            iAcertouCount = 0;
            iErrouCount = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";

            GerarJogo();

            txR.IsEnabled = true;
            btOK.IsEnabled = true;

            IniciarTimer();
        }

        private void IniciarTimer()
        {
            tempoRestante = 30;

            lbTempo.Text = $"Tempo: {tempoRestante}s";
            lbTempo.TextColor = Colors.Green;

            if (timer == null)
            {
                timer = Dispatcher.CreateTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += ContarTempo;
            }

            timer.Start();
        }

        private async void ContarTempo(object sender, EventArgs e)
        {
            tempoRestante--;

            lbTempo.Text = $"Tempo: {tempoRestante}s";

            if (tempoRestante > 10)
            {
                lbTempo.TextColor = Colors.Green;
            }
            else if (tempoRestante > 5)
            {
                lbTempo.TextColor = Colors.Yellow;
            }
            else
            {
                lbTempo.TextColor = Colors.Red;
            }

            if (tempoRestante <= 0)
            {
                timer?.Stop();

                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";

                await DisplayAlertAsync(
                    "Tempo esgotado",
                    "Você não respondeu a tempo!",
                    "OK");

                ProximaQuestao();

            }
        }

        private async void ProximaQuestao()
        {
            questaoAtual++;

            if (questaoAtual <= 10)
            {
                lbProgresso.Text = $"Questão {questaoAtual} de 10";

                GerarJogo();
                IniciarTimer();
            }
            else
            {
                txR.IsEnabled = false;
                btOK.IsEnabled = false;

                MostrarResultado();
            }
        }

        private async void MostrarResultado()
        {
            string classificacao;

            if (pontuacao >= 250)
            {
                classificacao = "Excelente!";
            }
            else if (pontuacao >= 150)
            {
                classificacao = "Muito bom!";
            }
            else if (pontuacao >= 75)
            {
                classificacao = "Bom!";
            }
            else
            {
                classificacao = "Precisa melhorar!";
            }

            await DisplayAlertAsync(
                "Fim de jogo!",
                $"Acertos: {iAcertouCount}\n" +
                $"Erros: {iErrouCount}\n" +
                $"Pontuação: {pontuacao}\n\n" +
                $"Classificação: {classificacao}",
                "OK");
        }
    }
}