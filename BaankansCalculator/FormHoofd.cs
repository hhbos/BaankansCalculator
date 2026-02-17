using Microsoft.Data.Sqlite;
using System.Data.Common;
using BaankansCalculator.Classes;
using Microsoft.VisualBasic;
using System.Diagnostics.Eventing.Reader;
using System.Data;

namespace BaankansCalculator
{
    public partial class FormHoofd : Form
    {
        private SqliteConnection _connection = new SqliteConnection();
        public FormHoofd()
        {
            InitializeComponent();
            textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Programma is gestart.{Environment.NewLine}");
            dataConnection();
            PersonenLaden();
            OpleidingenList();
            BeroepenList();
            ComboBoxenVerversen();
            buttonDatabaseReset.Enabled = !IsDatabaseLeeg();
        }

        bool dataBaseBeschikbaar()
        {
            return
                _connection != null && _connection.State == ConnectionState.Open;
        }

        private void DataReset()
        {
            if (!dataBaseBeschikbaar())
            {
                return;
            }

            using var command = _connection.CreateCommand();
            command.CommandText = """
                DELETE FROM personen;
                DELETE FROM sqlite_sequence WHERE name='personen';

                DELETE FROM opleidingen;
                DELETE FROM sqlite_sequence WHERE name='opleidingen';

                DELETE FROM beroepen;
                DELETE FROM sqlite_sequence WHERE name='beroepen';
                
                """;
            command.ExecuteNonQuery();

            flowLayoutPanel1.Controls.Clear();

            textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Alles is gewist.{Environment.NewLine}");
        }

        private bool IsDatabaseLeeg()
        {
            if (!dataBaseBeschikbaar())
            {
                return false;
            }

            using var command = _connection.CreateCommand();
            command.CommandText = """"
                SELECT COUNT(*) FROM personen;
                """";
            long count = (long)command.ExecuteScalar();
            return count == 0;
        }
        private void dataConnection()
        {
            try
            {
                string databasePath = Path.Combine(Application.StartupPath, "baankans.db");
                bool databaseBestaat = File.Exists(databasePath);

                SQLitePCL.Batteries.Init();
                _connection = new SqliteConnection($"Data Source={databasePath}");
                _connection.Open();

                if (dataBaseBeschikbaar())
                {
                    if (!databaseBestaat)
                    {
                        textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuwe database aangemaakt.{Environment.NewLine}");
                        maakTabellen();
                    }
                    else
                    {
                        textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Verbinding met database succesvol.{Environment.NewLine}");
                    }
                }
                else
                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij openen van database. Applicatie gaat verder zonder database.{Environment.NewLine}");

            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Fout bij openen van de database: {ex.Message}",
                        "Database fout",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij openen van database. Applicatie gaat verder zonder database.{Environment.NewLine}");
                _connection = null;
            }
        }

        private void maakTabellen()
        {
            if (!dataBaseBeschikbaar())
            {
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Database niet beschikbaar. Personen niet geladen.{Environment.NewLine}");
                return;
            }

            try
            {
                using (var command = _connection.CreateCommand())
                {
                    command.CommandText =
                    @"
                        CREATE TABLE IF NOT EXISTS personen (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            naam TEXT NOT NULL
                        );

                        CREATE TABLE IF NOT EXISTS opleidingen (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            naam TEXT NOT NULL
                        );
                        CREATE TABLE IF NOT EXISTS beroepen (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            naam TEXT NOT NULL
                        );
                    ";
                    command.ExecuteNonQuery();

                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Tabellen zijn succesvol aangemaakt of bestonden al.{Environment.NewLine}");
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Fout bij het maken van tabellen: {ex.Message}",
                        "Database fout",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij het maken van tabellen: {ex.Message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij het maken van tabellen: {ex.Message}{Environment.NewLine}");
                MessageBox.Show($"Onverwachte fout bij het maken van tabellen: {ex.Message}", "Database fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PersonenLaden()
        {
            if (!dataBaseBeschikbaar())
            {
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Database niet beschikbaar. Personen niet geladen.{Environment.NewLine}");
                return;
            }

            try
            {
                var command = _connection.CreateCommand();
                command.CommandText = "SELECT id, naam FROM personen";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Personen persoon = new Personen
                        {
                            Id = reader.GetInt32(0),
                            Naam = reader.GetString(1)
                        };
                        NieuwePanel(persoon);
                    }
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Fout bij het laden van personen: {ex.Message}",
                        "Database fout",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij het laden van personen: {ex.Message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij het laden van personen: {ex.Message}{Environment.NewLine}");
                MessageBox.Show($"Onverwachte fout bij het laden van personen: {ex.Message}", "Database fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private List<Opleidingen> OpleidingenList()
        {
            var opleidingen = new List<Opleidingen>();

            if (!dataBaseBeschikbaar())
            {
                return opleidingen;
            }

            try
            {
                using var command = _connection.CreateCommand();
                command.CommandText = "SELECT id, naam FROM opleidingen";

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    opleidingen.Add(new Opleidingen()
                    {
                        Id = reader.GetInt32(0),
                        Naam = reader.GetString(1)
                    });
                }

            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Fout bij het laden van opleidingen: {ex.Message}",
                        "Database fout",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij het laden van opleidingen: {ex.Message}{Environment.NewLine}");
                MessageBox.Show($"Onverwachte fout bij het laden van opleidingen: {ex.Message}", "Database fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return opleidingen;
        }

        private List<Beroepen> BeroepenList()
        {
            var beroepen = new List<Beroepen>();

            if (!dataBaseBeschikbaar())
            {
                return beroepen;
            }

            try
            {
                using var command = _connection.CreateCommand();
                command.CommandText = "SELECT id, naam FROM beroepen";

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    beroepen.Add(new Beroepen()
                    {
                        Id = reader.GetInt32(0),
                        Naam = reader.GetString(1)
                    });
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Fout bij het laden van beroepen: {ex.Message}",
                        "Database fout",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij het laden van beroepen: {ex.Message}{Environment.NewLine}");
                MessageBox.Show($"Onverwachte fout bij het laden van beroepen: {ex.Message}", "Database fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return beroepen;
        }

        private void NieuwePanel(Personen persoon)
        {
            Panel panel = new Panel();
            panel.Width = 478;
            panel.Height = 84;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Dock = DockStyle.Top;

            Label labelPanelNaam = new Label();
            labelPanelNaam.Text = persoon.Naam;
            labelPanelNaam.Location = new Point(14, 14);
            labelPanelNaam.Size = new Size(39, 15);
            labelPanelNaam.AutoSize = true;

            Button buttonWijzigen = new Button();
            buttonWijzigen.Text = "Wijzigen";
            buttonWijzigen.Location = new Point(85, 9);
            buttonWijzigen.Size = new Size(80, 23);

            Button buttonVerwijderen = new Button();
            buttonVerwijderen.Text = "Verwijderen";
            buttonVerwijderen.Location = new Point(166, 9);
            buttonVerwijderen.Size = new Size(80, 23);

            Label labelTotaleKans = new Label();
            labelTotaleKans.Text = "";
            labelTotaleKans.Location = new Point(360, 14);
            labelTotaleKans.Size = new Size(115, 15);

            Label labelPanelOpleiding = new Label();
            labelPanelOpleiding.Text = "Opleiding:";
            labelPanelOpleiding.Location = new Point(14, 39);
            labelPanelOpleiding.Size = new Size(62, 15);

            ComboBox comboboxOpleiding = new ComboBox();
            comboboxOpleiding.Name = "comboBoxOpleiding";
            comboboxOpleiding.Location = new Point(85, 34);
            comboboxOpleiding.Size = new Size(121, 23);
            comboboxOpleiding.DataSource = OpleidingenList();
            comboboxOpleiding.DisplayMember = "Naam";

            Label labelPanelBeroep = new Label();
            labelPanelBeroep.Text = "Beroep:";
            labelPanelBeroep.Location = new Point(227, 39);
            labelPanelBeroep.Size = new Size(47, 15);

            ComboBox comboboxBeroep = new ComboBox();
            comboboxBeroep.Name = "comboBoxBeroep";
            comboboxBeroep.Location = new Point(280, 34);
            comboboxBeroep.Size = new Size(121, 23);
            comboboxBeroep.DataSource = BeroepenList();
            comboboxBeroep.DisplayMember = "Naam";

            Button buttonBerekenKans = new Button();
            buttonBerekenKans.Text = "Bereken kans";
            buttonBerekenKans.Dock = DockStyle.Bottom;
            buttonBerekenKans.Tag = new Tuple<ComboBox, ComboBox, Label>(comboboxOpleiding, comboboxBeroep, labelTotaleKans);

            ProgressBar progressBarVoortgang = new ProgressBar();

            progressBarVoortgang.Dock = DockStyle.Bottom;
            progressBarVoortgang.Visible = false;

            panel.Controls.Add(labelPanelNaam);
            panel.Controls.Add(buttonWijzigen);
            panel.Controls.Add(buttonVerwijderen);
            panel.Controls.Add(labelTotaleKans);
            panel.Controls.Add(labelPanelOpleiding);
            panel.Controls.Add(comboboxOpleiding);
            panel.Controls.Add(labelPanelBeroep);
            panel.Controls.Add(comboboxBeroep);
            panel.Controls.Add(buttonBerekenKans);
            panel.Controls.Add(progressBarVoortgang);

            buttonWijzigen.Click += (s, e) =>
            {
                try
                {
                    string nieuweNaam = Microsoft.VisualBasic.Interaction.InputBox
                (
                    "Voer een nieuwe naam in:",
                    "Naam wijzigen",
                    persoon.Naam
                );

                    if (string.IsNullOrWhiteSpace(nieuweNaam))
                    {
                        MessageBox.Show("Naam mag niet leeg zijn.",
                                        "Validatie",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return;
                    }

                    using var command = _connection.CreateCommand();
                    command.CommandText = """
                    UPDATE personen SET naam = $nieuwenaam WHERE id= $id
                    """;
                    command.Parameters.AddWithValue("$nieuwenaam", nieuweNaam);
                    command.Parameters.AddWithValue("$id", persoon.Id);
                    command.ExecuteNonQuery();

                    persoon.Naam = nieuweNaam;
                    labelPanelNaam.Text = nieuweNaam;

                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Persoon gewijzigd: {persoon.Naam}.{Environment.NewLine}");
                }
                catch (SqliteException ex)
                {
                    MessageBox.Show($"Fout bij het wijzigen van de naam: {ex.Message}",
                                    "Database fout",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Onverwachte fout bij wijzigen: {ex.Message}",
                                    "Fout",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij wijzigen: {ex.Message}{Environment.NewLine}");
                }
            };

            buttonVerwijderen.Click += (s, e) =>
            {
                try
                {
                    var confirm = MessageBox.Show("Weet je zeker dat je deze persoon wilt verwijderen?",
                    "Database reset", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes)
                        return;

                    using var command = _connection.CreateCommand();
                    command.CommandText = """
                    DELETE FROM personen WHERE id = $id;
                    """;
                    command.Parameters.AddWithValue("$id", persoon.Id);
                    command.ExecuteNonQuery();

                    if (progressBarHoofd.Visible == true)
                    {
                        buttonDatabaseReset.Enabled = false;
                    }
                    else
                        buttonDatabaseReset.Enabled = !IsDatabaseLeeg();

                    flowLayoutPanel1.Controls.Remove(panel);
                    panel.Dispose();

                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Persoon verwijderd: {persoon.Naam}.{Environment.NewLine}");
                }
                catch (SqliteException ex)
                {
                    MessageBox.Show($"Fout bij het verwijderen van de persoon: {ex.Message}",
                                    "Database fout",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Onverwachte fout bij verwijderen: {ex.Message}",
                                    "Fout",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij verwijderen: {ex.Message}{Environment.NewLine}");
                }
            };

            buttonBerekenKans.Click += async (s, e) =>
            {
                var tuple = buttonBerekenKans.Tag as Tuple<ComboBox, ComboBox, Label>;
                if (tuple == null) return;

                var comboOpleiding = tuple.Item1;
                var comboBeroep = tuple.Item2;
                var labelKans = tuple.Item3;

                if (comboOpleiding.SelectedItem == null && comboBeroep.SelectedItem == null)
                {
                    MessageBox.Show("Selecteer een opleiding en een beroep.",
                                    "Selectie vereist",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
                if (comboOpleiding.SelectedItem == null)
                {
                    MessageBox.Show("Selecteer een opleiding.",
                                    "Selectie vereist",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
                if (comboBeroep.SelectedItem == null)
                {
                    MessageBox.Show("Selecteer een beroep.",
                                    "Selectie vereist",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Berekening is gestart voor {labelPanelNaam.Text}. Gekozen opleiding is {comboOpleiding.Text} en gekozen beroep is {comboBeroep.Text}.{Environment.NewLine}");

                progressBarHoofd.Show();
                buttonBerekenKans.Visible = false;
                progressBarVoortgang.Value = 0;
                progressBarVoortgang.Visible = true;
                buttonWijzigen.Enabled = false;
                buttonVerwijderen.Enabled = false;
                comboBeroep.Enabled = false;
                comboOpleiding.Enabled = false;
                buttonDatabaseReset.Enabled = false;

                Random random = new Random();
                double kansOpleiding = random.NextDouble();
                double kansBeroep = random.NextDouble();

                int totalePauze = random.Next(10000, 100001);
                int updateInterval = totalePauze / 100;

                for (int i = 1; i <= 100; i++)
                {
                    await Task.Delay(updateInterval);
                    progressBarVoortgang.Value = i * 1;
                    UpdateHoofdProgress();
                }

                double totaleKans = kansOpleiding * kansBeroep * 100;
                labelTotaleKans.Text = $"Totale kans: {totaleKans:0.00}%";

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Berekening klaar! Totale kans op een baan voor {labelPanelNaam.Text} is {totaleKans:0.00}%{Environment.NewLine}");

                bool nogActief = flowLayoutPanel1
                                 .Controls
                                 .OfType<Panel>()
                                 .Select(p => p.Controls
                                 .OfType<ProgressBar>()
                                 .FirstOrDefault(pb => pb.Visible))
                                 .Any(pb => pb != null && pb.Value < 100);

                if (!nogActief)
                {
                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Alle berekeningen zijn uitgevoerd.{Environment.NewLine}");
                    progressBarHoofd.Visible = false;
                    buttonAddBeroep.Enabled = true;
                    buttonAddOpleiding.Enabled = true;
                    textBoxBeroep.Enabled = true;
                    textBoxOpleiding.Enabled = true;
                }

                progressBarVoortgang.Value = 0;
                buttonBerekenKans.Visible = true;
                progressBarVoortgang.Visible = false;
                buttonWijzigen.Enabled = true;
                buttonVerwijderen.Enabled = true;
                comboBeroep.Enabled = true;
                comboOpleiding.Enabled = true;

                if (progressBarHoofd.Visible == true)
                    buttonDatabaseReset.Enabled = false;
                else if (progressBarHoofd.Visible == false)
                    buttonDatabaseReset.Enabled = true;

            };

            panel.Controls.Add(labelPanelNaam);
            panel.Controls.Add(buttonVerwijderen);
            flowLayoutPanel1.Controls.Add(panel);
        }

        private void UpdateHoofdProgress()
        {
            var actieveProgressBars = flowLayoutPanel1.Controls
                .OfType<Panel>()
                .Select(p => p.Controls.OfType<ProgressBar>().FirstOrDefault(pb => pb.Visible))
                .Where(pb => pb != null)
                .ToList();

            int totaal = actieveProgressBars.Sum(pb => pb.Value);
            int gemiddelde = (int)Math.Round((double)totaal / actieveProgressBars.Count);
            progressBarHoofd.Value = Math.Min(gemiddelde, 100);

            if (progressBarHoofd.Visible == true)
                buttonDatabaseReset.Enabled = false;
        }

        private void ComboBoxenVerversen()
        {
            foreach (Control panel in flowLayoutPanel1.Controls)
            {
                foreach (Control control in panel.Controls)
                {
                    if (control is ComboBox comboBoxOpleiding && comboBoxOpleiding.Name == "comboBoxOpleiding")
                    {
                        comboBoxOpleiding.DataSource = OpleidingenList();
                        comboBoxOpleiding.DisplayMember = "Naam";
                    }
                    if (control is ComboBox comboBoxBeroep && comboBoxBeroep.Name == "comboBoxBeroep")
                    {
                        comboBoxBeroep.DataSource = BeroepenList();
                        comboBoxBeroep.DisplayMember = "Naam";
                    }
                }
            }
        }

        private void buttonAddNaam_Click(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Controls.Count >= 10)
            {
                MessageBox.Show("Er kunnen maximaal 10 personen worden toegevoegd.",
                                "Limiet bereikt",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                                );
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuwe persoon toevoegen niet mogelijk: Limiet bereikt.{Environment.NewLine}");

                textBoxNaam.Clear();
                textBoxNaam.Focus();

                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxNaam.Text))
            {
                MessageBox.Show("Naam mag niet leeg zijn.",
                                "Validatie",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                textBoxNaam.Focus();
                textBoxNaam.SelectionStart = 0;
                return;
            }

            if (!dataBaseBeschikbaar())
            {
                MessageBox.Show("Database is niet beschikbaar. Persoon kan niet worden opgeslagen.",
                      "Database",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Warning);

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Persoon niet toegevoegd: Database niet beschikbaar.{Environment.NewLine}");

                textBoxNaam.Focus();
                textBoxNaam.Clear();
                textBoxNaam.SelectionStart = 0;
                return;
            }

            try
            {
                using var command = _connection.CreateCommand();

                command.CommandText = "INSERT INTO personen (naam) VALUES ($naam)";
                command.Parameters.AddWithValue("$naam", textBoxNaam.Text);
                command.ExecuteNonQuery();

                command.CommandText = "SELECT last_insert_rowid()";
                long id = (long)command.ExecuteScalar();

                Personen persoon = new Personen
                {
                    Id = (int)id,
                    Naam = textBoxNaam.Text
                };

                NieuwePanel(persoon);

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuwe persoon toegevoegd: {textBoxNaam.Text}.{Environment.NewLine}");

                textBoxNaam.Clear();
                textBoxNaam.Focus();

                if (progressBarHoofd.Visible == true)
                {
                    buttonDatabaseReset.Enabled = false;
                }
                else
                    buttonDatabaseReset.Enabled = !IsDatabaseLeeg();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Fout bij toevoegen van persoon: {ex.Message}",
                                "Database fout",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij toevoegen persoon: {ex.Message}{Environment.NewLine}");
            }
        }

        private void buttonAddOpleiding_Click(object sender, EventArgs e)
        {
            try
            {
                if (OpleidingenList().Count >= 10)
                {
                    MessageBox.Show("Er kunnen maximaal 10 opleidingen worden toegevoegd.",
                                    "Limiet bereikt",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuwe opleiding toevoegen niet mogelijk: Limiet bereikt.{Environment.NewLine}");

                    textBoxOpleiding.Clear();
                    textBoxOpleiding.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxOpleiding.Text))
                {
                    MessageBox.Show("Opleiding mag niet leeg zijn.",
                                    "Validatie",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    textBoxOpleiding.Focus();
                    textBoxOpleiding.SelectionStart = 0;
                    return;
                }

                if (!dataBaseBeschikbaar())
                {
                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Database niet beschikbaar. Opleiding niet toegevoegd.{Environment.NewLine}");
                    MessageBox.Show("Database is niet beschikbaar. Kan geen opleiding toevoegen.",
                                    "Database fout",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    textBoxOpleiding.Focus();
                    textBoxOpleiding.Clear();
                    textBoxOpleiding.SelectionStart = 0;
                    return;
                }

                using var command = _connection.CreateCommand();
                command.CommandText = "INSERT INTO opleidingen (naam) VALUES ($naam)";
                command.Parameters.AddWithValue("$naam", textBoxOpleiding.Text);
                command.ExecuteNonQuery();

                command.CommandText = "SELECT last_insert_rowid()";
                long nieuwId = (long)command.ExecuteScalar();

                OpleidingenList();
                ComboBoxenVerversen();

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuwe opleiding toegevoegd: {textBoxOpleiding.Text}.{Environment.NewLine}");

                textBoxOpleiding.Clear();
                textBoxOpleiding.Focus();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Databasefout bij toevoegen opleiding: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij toevoegen opleiding: {ex.Message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Onverwachte fout bij toevoegen opleiding: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij toevoegen opleiding: {ex.Message}{Environment.NewLine}");
            }
        }

        private void buttonAddBeroep_Click(object sender, EventArgs e)
        {
            try
            {
                if (BeroepenList().Count >= 10)
                {
                    MessageBox.Show("Er kunnen maximaal 10 beroepen worden toegevoegd.",
                                    "Limiet bereikt",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                    );

                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuw beroep toegevoegen niet mogelijk: Limiet bereikt.{Environment.NewLine}");

                    textBoxBeroep.Clear();
                    textBoxBeroep.Focus();

                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxBeroep.Text))
                {
                    MessageBox.Show("Beroep mag niet leeg zijn.",
                                    "Validatie",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    textBoxBeroep.Focus();
                    textBoxBeroep.SelectionStart = 0;
                    return;
                }

                if (!dataBaseBeschikbaar())
                {
                    textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Database niet beschikbaar. Beroep niet toegevoegd.{Environment.NewLine}");
                    MessageBox.Show("Database is niet beschikbaar. Kan geen beroep toevoegen.",
                                    "Database fout",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    textBoxBeroep.Focus();
                    textBoxBeroep.Clear();
                    textBoxBeroep.SelectionStart = 0;
                    return;
                }

                var command = _connection.CreateCommand();

                #region snippet_Parameter
                command.CommandText = "INSERT INTO beroepen (naam) VALUES ($naam)";
                command.Parameters.AddWithValue("$naam", textBoxBeroep.Text);
                #endregion
                command.ExecuteNonQuery();

                BeroepenList();
                ComboBoxenVerversen();

                command.CommandText = "SELECT last_insert_rowid()";

                Beroepen beroep = new Beroepen
                {
                    Naam = textBoxBeroep.Text
                };

                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Nieuw beroep toegevoegd: {textBoxBeroep.Text}.{Environment.NewLine}");

                textBoxBeroep.Clear();
                textBoxBeroep.Focus();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Databasefout bij toevoegen beroep: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Fout bij toevoegen beroep: {ex.Message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Onverwachte fout bij toevoegen beroep: {ex.Message}", "Fout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Onverwachte fout bij toevoegen beroep: {ex.Message}{Environment.NewLine}");
            }
        }

        private void buttonDatabaseReset_Click(object sender, EventArgs e)
        {
            if (!dataBaseBeschikbaar())
            {
                MessageBox.Show("Database is niet beschikbaar. Database resetten niet mogelijk.",
                "Database fout",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                textBoxTerminal.AppendText($"{DateTime.Now:HH:mm:ss} Database niet beschikbaar. Data resetten niet mogelijk.{Environment.NewLine}");
                return;
            }

            var confirm = MessageBox.Show("Weet je zeker dat je alles wilt wissen?",
                "Database reset", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            DataReset();
            PersonenLaden();
            OpleidingenList();
            BeroepenList();
            buttonDatabaseReset.Enabled = !IsDatabaseLeeg();
        }

        private void textBoxNaam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonAddNaam.PerformClick();
            }
        }

        private void textBoxOpleiding_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonAddOpleiding.PerformClick();
            }
        }

        private void textBoxBeroep_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonAddBeroep.PerformClick();
            }
        }
    }

}