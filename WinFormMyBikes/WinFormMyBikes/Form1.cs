using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibMyBikes.bus;
using System.Xml;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace WinFormMyBikes
{
    public partial class Form1 : Form
    {
        List<Bike> ListOfBikes = new List<Bike>();
        List<Bike> ListOfBikes2 = new List<Bike>();
        List<RoadBike> ListOfRoadBikes = new List<RoadBike>();
        List<MountainBike> ListOfMountainBikes = new List<MountainBike>();
        List<ElectricBike> ListOfElectricBike = new List<ElectricBike>();
        int index = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
          
                EnumBikeType bikeType;
                Enum.TryParse(comboBoxBikeType.Text, out bikeType);
                EnumColor color;
                Enum.TryParse(comboBoxColor.Text, out color);
                EnumSuspension suspensiontype;
                Enum.TryParse(comboBoxSuspensionType.Text, out suspensiontype);
                EnumTransmission transmissiontype;
                Enum.TryParse(comboBoxTransmission.Text, out transmissiontype);
                EnumTheftAlarm theftalarmtype;
                Enum.TryParse(comboBoxTheftAlarm.Text, out theftalarmtype);

                Date currentDate = new Date();

                if (bikeType == EnumBikeType.RoadBike)
                {
                try
                {
                    RoadBike bike = new RoadBike(Convert.ToInt64(this.textBoxNumber.Text), this.textBoxMake.Text,
                                   Convert.ToDouble(this.textBoxSpeed.Text), color, bikeType, suspensiontype, Convert.ToDouble(this.textBoxGroundHeight.Text));
                    currentDate.Month = Convert.ToInt32(this.textBoxMonth.Text);
                    currentDate.Day = Convert.ToInt32(this.textBoxDay.Text);
                    currentDate.Year = Convert.ToInt32(this.textBoxYear.Text);
                    bike.Date = currentDate;
                    ListOfBikes.Add(bike);
                    ListOfRoadBikes.Add(bike);
                    ListOfBikes2 = ListOfBikes;
                }
                catch (NotInRangeException nrex)
                {
                    MessageBox.Show(nrex.Message);

                    textBoxMonth.Clear();
                    textBoxMonth.Focus();
                    textBoxDay.Clear();
                    textBoxDay.Focus();
                    textBoxYear.Clear();
                    textBoxYear.Focus();
                }
                catch (NotNullException nnex)
                {
                    MessageBox.Show(nnex.Message);

                    textBoxNumber.Clear();
                    textBoxNumber.Focus();
                    textBoxMake.Clear();
                    textBoxMake.Focus();
                    textBoxSpeed.Clear();
                    textBoxSpeed.Focus();
                    textBoxGroundHeight.Clear();
                    textBoxGroundHeight.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }
                else if (bikeType == EnumBikeType.MountainBike)
                {
                try
                {
                    MountainBike bike = new MountainBike(Convert.ToInt64(this.textBoxNumber.Text), this.textBoxMake.Text,
                                    Convert.ToDouble(this.textBoxSpeed.Text), color, bikeType, Convert.ToDouble(this.textBoxSeatHeight.Text));
                    currentDate.Month = Convert.ToInt32(this.textBoxMonth.Text);
                    currentDate.Day = Convert.ToInt32(this.textBoxDay.Text);
                    currentDate.Year = Convert.ToInt32(this.textBoxYear.Text);
                    bike.Date = currentDate;
                    ListOfBikes.Add(bike);
                    ListOfMountainBikes.Add(bike);
                    ListOfBikes2 = ListOfBikes;
                }
                catch (NotInRangeException nrex)
                {
                    MessageBox.Show(nrex.Message);

                    textBoxMonth.Clear();
                    textBoxMonth.Focus();
                    textBoxDay.Clear();
                    textBoxDay.Focus();
                    textBoxYear.Clear();
                    textBoxYear.Focus();
                }
                catch (NotNullException nnex)
                {
                    MessageBox.Show(nnex.Message);

                    textBoxNumber.Clear();
                    textBoxNumber.Focus();
                    textBoxMake.Clear();
                    textBoxMake.Focus();
                    textBoxSpeed.Clear();
                    textBoxSpeed.Focus();
                    textBoxSeatHeight.Clear();
                    textBoxSeatHeight.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }
                else if (bikeType == EnumBikeType.ElectricBike)
                {
                try
                {
                    ElectricBike bike = new ElectricBike(Convert.ToInt64(this.textBoxNumber.Text), this.textBoxMake.Text,
                                   Convert.ToDouble(this.textBoxSpeed.Text), color, bikeType, transmissiontype, theftalarmtype);
                    currentDate.Month = Convert.ToInt32(this.textBoxMonth.Text);
                    currentDate.Day = Convert.ToInt32(this.textBoxDay.Text);
                    currentDate.Year = Convert.ToInt32(this.textBoxYear.Text);
                    bike.Date = currentDate;
                    ListOfBikes.Add(bike);
                    ListOfElectricBike.Add(bike);
                    ListOfBikes2 = ListOfBikes;
                }
                catch (NotInRangeException nrex)
                {
                    MessageBox.Show(nrex.Message);

                    textBoxMonth.Clear();
                    textBoxMonth.Focus();
                    textBoxDay.Clear();
                    textBoxDay.Focus();
                    textBoxYear.Clear();
                    textBoxYear.Focus();
                }
                catch (NotNullException nnex)
                {
                    MessageBox.Show(nnex.Message);

                    textBoxNumber.Clear();
                    textBoxNumber.Focus();
                    textBoxMake.Clear();
                    textBoxMake.Focus();
                    textBoxSpeed.Clear();
                    textBoxSpeed.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }
           
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            EnumBikeType bikeType;
            Enum.TryParse(comboBoxBikeType.Text, out bikeType);
            this.listBoxBikes.Items.Clear();

            if (ListOfBikes.Count > 0)
            {
                foreach (Bike member in ListOfBikes)
                {
                    if (member is RoadBike)
                    {
                        RoadBike roadBike = (RoadBike)member;
                        //this.listBoxSchoolMembers.Items.Add(((Teacher)member).GetStringFormat());

                        this.listBoxBikes.Items.Add(roadBike);
                    }

                    else if (member is MountainBike)
                    {
                        MountainBike mountainBike = (MountainBike)member;
                        this.listBoxBikes.Items.Add(mountainBike);
                    }
                    else if (member is ElectricBike)
                    {
                        ElectricBike electricBike = (ElectricBike)member;
                        this.listBoxBikes.Items.Add(electricBike);
                    }
                }
            }
            else { MessageBox.Show("NO DATA in the list"); }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (EnumBikeType type in Enum.GetValues(typeof(EnumBikeType)))
            {
                this.comboBoxBikeType.Items.Add(type);
            }
            foreach (EnumColor type in Enum.GetValues(typeof(EnumColor)))
            {
                this.comboBoxColor.Items.Add(type);
            }
            foreach (EnumSuspension type in Enum.GetValues(typeof(EnumSuspension)))
            {
                this.comboBoxSuspensionType.Items.Add(type);
            }
            foreach (EnumTransmission type in Enum.GetValues(typeof(EnumTransmission)))
            {
                this.comboBoxTransmission.Items.Add(type);
            }
            foreach (EnumTheftAlarm type in Enum.GetValues(typeof(EnumTheftAlarm)))
            {
                this.comboBoxTheftAlarm.Items.Add(type);
            }
            comboBoxBikeType.Text = Convert.ToString(EnumBikeType.Undefined);
            comboBoxColor.Text = Convert.ToString(EnumColor.Undefined);
            comboBoxSuspensionType.Text = Convert.ToString(EnumSuspension.Undefined);
            comboBoxTransmission.Text = Convert.ToString(EnumTransmission.Undefined);
            comboBoxTheftAlarm.Text = Convert.ToString(EnumTheftAlarm.Undefined);

            this.listBoxBikes.Items.Clear();
            this.ListOfBikes.Clear();

            ListOfBikes2 = FileHandler.ReadFromSerializedFile();

            if (ListOfBikes2.Count > 0)
            {
                foreach (Bike record in ListOfBikes2)
                {
                    this.listBoxBikes.Items.Add(record);
                }
            }
            else MessageBox.Show("NO DATA in PHYSICAL FILE");
            this.listBoxBikes.Items.Clear();
            DisplayListViewBikes(ListOfBikes2);
        }

        private void comboBoxBikeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnumBikeType bikeType;
            Enum.TryParse(comboBoxBikeType.Text, out bikeType);

            if (bikeType == EnumBikeType.RoadBike)
            {
                this.textBoxGroundHeight.Enabled = true;
                this.comboBoxSuspensionType.Enabled = true;
                this.textBoxSeatHeight.Enabled = false;
                this.comboBoxTheftAlarm.Enabled = false;
                this.comboBoxTransmission.Enabled = false;
            }
            else if (bikeType == EnumBikeType.MountainBike)
            {
                this.textBoxGroundHeight.Enabled = false;
                this.comboBoxSuspensionType.Enabled = false;
                this.textBoxSeatHeight.Enabled = true;
                this.comboBoxTheftAlarm.Enabled = false;
                this.comboBoxTransmission.Enabled = false;
            }
            else if (bikeType == EnumBikeType.ElectricBike)
            {
                this.textBoxGroundHeight.Enabled = false;
                this.comboBoxSuspensionType.Enabled = false;
                this.textBoxSeatHeight.Enabled = false;
                this.comboBoxTheftAlarm.Enabled = true;
                this.comboBoxTransmission.Enabled = true;
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            foreach (Control currentControl in Controls)
            {
                if (currentControl is TextBox)
                {
                    currentControl.Text = "";
                }
            }

            this.textBoxNumber.Focus();
            this.listBoxBikes.Items.Clear();
            this.comboBoxSuspensionType.Enabled = true;
            this.textBoxSeatHeight.Enabled = true;
            this.textBoxGroundHeight.Enabled = true;
            this.comboBoxTheftAlarm.Enabled = true;
            this.comboBoxTransmission.Enabled = true;
            comboBoxBikeType.Text = Convert.ToString(EnumBikeType.Undefined);
            comboBoxColor.Text = Convert.ToString(EnumColor.Undefined);
            comboBoxSuspensionType.Text = Convert.ToString(EnumSuspension.Undefined);
            comboBoxTransmission.Text = Convert.ToString(EnumTransmission.Undefined);
            comboBoxTheftAlarm.Text = Convert.ToString(EnumTheftAlarm.Undefined);
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            bool found = false;
            bool found2 = false;
            bool found3 = false;
            // Bike foundMember = new Bike();
            RoadBike foundRoadBike = new RoadBike();
            MountainBike foundMountainBike = new MountainBike();
            ElectricBike foundElectricBike = new ElectricBike();
            ListOfRoadBikes.Add(foundRoadBike);
            ListOfMountainBikes.Add(foundMountainBike);
            ListOfElectricBike.Add(foundElectricBike);

            foreach (RoadBike member in ListOfRoadBikes)
            {
                if (member.SerialNumber == Convert.ToInt32(this.textBoxKey.Text))
                {
                    found = true;
                    foundRoadBike = member;
                    break;
                }
            }
            foreach (MountainBike member in ListOfMountainBikes)
            {
                if (member.SerialNumber == Convert.ToInt32(this.textBoxKey.Text))
                {
                    found2 = true;
                    foundMountainBike = member;
                    break;
                }
            }
            foreach (ElectricBike member in ListOfElectricBike)
            {
                if (member.SerialNumber == Convert.ToInt32(this.textBoxKey.Text))
                {
                    found3 = true;
                    foundElectricBike = member;
                    break;
                }
            }
            if (found)
            {
                MessageBox.Show(Convert.ToString((RoadBike)foundRoadBike));
            }
            else if (found2)
            {
                MessageBox.Show(Convert.ToString((MountainBike)foundMountainBike));
            }
            else if (found3)
            {
                MessageBox.Show(Convert.ToString((ElectricBike)foundElectricBike));
            }
            else
            {
                MessageBox.Show("Bike " + this.textBoxKey.Text + " NOT Found in the List of Bikes");
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("We are closing the Application");
            this.Close();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (this.comboBoxBikeType.Text == EnumBikeType.MountainBike.ToString())
            {
                this.ListOfMountainBikes[index].SerialNumber = Convert.ToInt64(this.textBoxNumber.Text);
                this.ListOfMountainBikes[index].Date.Month = Convert.ToInt32(this.textBoxMonth.Text);
                this.ListOfMountainBikes[index].Date.Day = Convert.ToInt32(this.textBoxDay.Text);
                this.ListOfMountainBikes[index].Date.Year = Convert.ToInt32(this.textBoxYear.Text);
                this.ListOfMountainBikes[index].Make = this.textBoxMake.Text;
                this.ListOfMountainBikes[index].Speed = Convert.ToDouble(this.textBoxSpeed.Text);
                this.ListOfMountainBikes[index].SeatHeight = Convert.ToDouble(this.textBoxSeatHeight.Text);
            }
            else if (this.comboBoxBikeType.Text == EnumBikeType.RoadBike.ToString())
            {
                this.ListOfRoadBikes[index].SerialNumber = Convert.ToInt64(this.textBoxNumber.Text);
                this.ListOfRoadBikes[index].Date.Month = Convert.ToInt32(this.textBoxMonth.Text);
                this.ListOfRoadBikes[index].Date.Day = Convert.ToInt32(this.textBoxDay.Text);
                this.ListOfRoadBikes[index].Date.Year = Convert.ToInt32(this.textBoxYear.Text);
                this.ListOfRoadBikes[index].Make = this.textBoxMake.Text;
                this.ListOfRoadBikes[index].Speed = Convert.ToDouble(this.textBoxSpeed.Text);
                this.ListOfRoadBikes[index].Suspension = (EnumSuspension)Enum.Parse(typeof(EnumSuspension), comboBoxSuspensionType.Text, true);
                this.ListOfRoadBikes[index].HeightFromGround = Convert.ToDouble(this.textBoxGroundHeight.Text);
            }
            else
            {
                this.ListOfElectricBike[index].SerialNumber = Convert.ToInt64(this.textBoxNumber.Text);
                this.ListOfElectricBike[index].Date.Month = Convert.ToInt32(this.textBoxMonth.Text);
                this.ListOfElectricBike[index].Date.Day = Convert.ToInt32(this.textBoxDay.Text);
                this.ListOfElectricBike[index].Date.Year = Convert.ToInt32(this.textBoxYear.Text);
                this.ListOfElectricBike[index].Make = this.textBoxMake.Text;
                this.ListOfElectricBike[index].Speed = Convert.ToDouble(this.textBoxSpeed.Text);
                this.ListOfElectricBike[index].Transmission = (EnumTransmission)Enum.Parse(typeof(EnumTransmission), comboBoxTransmission.Text, true);
                this.ListOfElectricBike[index].TheftAlarm = (EnumTheftAlarm)Enum.Parse(typeof(EnumTheftAlarm), comboBoxTheftAlarm.Text, true);
            }

            ListOfBikes.Clear();

            foreach (MountainBike record in ListOfMountainBikes)
                ListOfBikes.Add(record);
            foreach (RoadBike record in ListOfRoadBikes)
                ListOfBikes.Add(record);
            foreach (ElectricBike record in ListOfElectricBike)
                ListOfBikes.Add(record);
            MessageBox.Show("Information has been updated!");

            {//Function Reset
                foreach (Control currentControl in Controls)
                {
                    if (currentControl is TextBox)
                    {
                        currentControl.Text = "";
                    }
                }

                this.textBoxNumber.Focus();
                this.listBoxBikes.Items.Clear();
                this.comboBoxSuspensionType.Enabled = true;
                this.textBoxSeatHeight.Enabled = true;
                this.textBoxGroundHeight.Enabled = true;
                comboBoxBikeType.Text = Convert.ToString(EnumBikeType.Undefined);
                comboBoxColor.Text = Convert.ToString(EnumColor.Undefined);
                comboBoxSuspensionType.Text = Convert.ToString(EnumSuspension.Undefined);
                comboBoxTransmission.Text = Convert.ToString(EnumTransmission.Undefined);
                comboBoxTheftAlarm.Text = Convert.ToString(EnumTheftAlarm.Undefined);
            }
            //this.ListOfBikes[index].SerialNumber = Convert.ToInt64(this.textBoxNumber.Text);
            //this.ListOfBikes[index].Make = this.textBoxMake.Text;
            //this.ListOfBikes[index].Speed = Convert.ToDouble(this.textBoxSpeed.Text);
            //this.ListOfBikes[index].Color = (EnumColor)Enum.Parse(typeof(EnumColor), comboBoxColor.Text, true);
            //this.ListOfBikes[index].Date.Month = Convert.ToInt32(this.textBoxMonth.Text);
            //this.ListOfBikes[index].Date.Day = Convert.ToInt32(this.textBoxDay.Text);
            //this.ListOfBikes[index].Date.Year = Convert.ToInt32(this.textBoxYear.Text);
            //this.ListOfBikes[index].Suspension = (EnumSuspension)Enum.Parse(typeof(EnumSuspension), comboBoxSuspensionType.Text, true);
            //this.ListOfBikes[index].RoadBike.SeatHeight = Convert.ToDouble(this.textBoxSeatHeight.Text);

            //this.ListOfRoadBikes[index].SerialNumber = Convert.ToInt64(this.textBoxNumber.Text);
            //this.ListOfRoadBikes[index].Make = this.textBoxMake.Text;
            //this.ListOfRoadBikes[index].Speed = Convert.ToDouble(this.textBoxSpeed.Text);
            //this.ListOfRoadBikes[index].Color = (EnumColor)Enum.Parse(typeof(EnumColor), comboBoxColor.Text, true);
            //this.ListOfRoadBikes[index].Date.Month = Convert.ToInt32(this.textBoxMonth.Text);
            //this.ListOfRoadBikes[index].Date.Day = Convert.ToInt32(this.textBoxDay.Text);
            //this.ListOfRoadBikes[index].Date.Year = Convert.ToInt32(this.textBoxYear.Text);
            //this.ListOfRoadBikes[index].Suspension = (EnumSuspension)Enum.Parse(typeof(EnumSuspension), comboBoxSuspensionType.Text, true);

            //this.ListOfMountainBikes[index2].SerialNumber = Convert.ToInt64(this.textBoxNumber.Text);
            //this.ListOfMountainBikes[index2].Make = this.textBoxMake.Text;
            //this.ListOfMountainBikes[index2].Speed = Convert.ToDouble(this.textBoxSpeed.Text);
            //this.ListOfMountainBikes[index2].Color = (EnumColor)Enum.Parse(typeof(EnumColor), comboBoxColor.Text, true);
            //this.ListOfMountainBikes[index2].Date.Month = Convert.ToInt32(this.textBoxMonth.Text);
            //this.ListOfMountainBikes[index2].Date.Day = Convert.ToInt32(this.textBoxDay.Text);
            //this.ListOfMountainBikes[index2].Date.Year = Convert.ToInt32(this.textBoxYear.Text);
            //this.ListOfMountainBikes[index2].SeatHeight = Convert.ToDouble(this.textBoxSeatHeight.Text);
        }

        private void listBoxBikes_SelectedIndexChanged(object sender, EventArgs e)
        {
            index = this.listBoxBikes.SelectedIndex;
            if (this.comboBoxBikeType.Text == "Undefined")
            {
                MessageBox.Show("reset and select bike type before updating");
            }
            if (this.comboBoxBikeType.Text == "RoadBike")
            {
                this.textBoxNumber.Text = Convert.ToString(this.ListOfRoadBikes[index].SerialNumber);
                this.textBoxMake.Text = this.ListOfRoadBikes[index].Make;
                this.textBoxSpeed.Text = Convert.ToString(this.ListOfRoadBikes[index].Speed);
                this.comboBoxColor.Text = Convert.ToString(this.ListOfRoadBikes[index].Color);
                this.textBoxMonth.Text = Convert.ToString(this.ListOfRoadBikes[index].Date.Month);
                this.textBoxDay.Text = Convert.ToString(this.ListOfRoadBikes[index].Date.Day);
                this.textBoxYear.Text = Convert.ToString(this.ListOfRoadBikes[index].Date.Year);
                this.comboBoxSuspensionType.Text = Convert.ToString(this.ListOfRoadBikes[index].Suspension);
                this.textBoxGroundHeight.Text = Convert.ToString(this.ListOfRoadBikes[index].HeightFromGround);
            }
            else if (this.comboBoxBikeType.Text == "MountainBike")
            {
                this.textBoxNumber.Text = Convert.ToString(this.ListOfMountainBikes[index].SerialNumber);
                this.textBoxMake.Text = this.ListOfMountainBikes[index].Make;
                this.textBoxSpeed.Text = Convert.ToString(this.ListOfMountainBikes[index].Speed);
                this.comboBoxColor.Text = Convert.ToString(this.ListOfMountainBikes[index].Color);
                this.textBoxMonth.Text = Convert.ToString(this.ListOfMountainBikes[index].Date.Month);
                this.textBoxDay.Text = Convert.ToString(this.ListOfMountainBikes[index].Date.Day);
                this.textBoxYear.Text = Convert.ToString(this.ListOfMountainBikes[index].Date.Year);
                this.textBoxSeatHeight.Text = Convert.ToString(this.ListOfMountainBikes[index].SeatHeight);
            }
            else if (this.comboBoxBikeType.Text == "ElectricBike")
            {
                this.textBoxNumber.Text = Convert.ToString(this.ListOfElectricBike[index].SerialNumber);
                this.textBoxMake.Text = this.ListOfElectricBike[index].Make;
                this.textBoxSpeed.Text = Convert.ToString(this.ListOfElectricBike[index].Speed);
                this.comboBoxColor.Text = Convert.ToString(this.ListOfElectricBike[index].Color);
                this.textBoxMonth.Text = Convert.ToString(this.ListOfElectricBike[index].Date.Month);
                this.textBoxDay.Text = Convert.ToString(this.ListOfElectricBike[index].Date.Day);
                this.textBoxYear.Text = Convert.ToString(this.ListOfElectricBike[index].Date.Year);
                this.comboBoxTransmission.Text = Convert.ToString(this.ListOfElectricBike[index].Transmission);
                this.comboBoxTheftAlarm.Text = Convert.ToString(this.ListOfElectricBike[index].TheftAlarm);
            }


            //EnumSuspension suspensiontype;
            //Enum.TryParse(comboBoxSuspensionType.Text, out suspensiontype);
            //EnumSuspension suspension = new EnumSuspension();

            //index = this.listBoxBikes.SelectedIndex;

            //this.textBoxNumber.Text = Convert.ToString(this.ListOfBikes[index].SerialNumber);
            //this.textBoxMake.Text = this.ListOfBikes[index].Make;
            //this.textBoxSpeed.Text = Convert.ToString(this.ListOfBikes[index].Speed);
            //this.comboBoxColor.Text = Convert.ToString(this.ListOfBikes[index].Color);
            //this.textBoxMonth.Text = Convert.ToString(this.ListOfBikes[index].Date.Month);
            //this.textBoxDay.Text = Convert.ToString(this.ListOfBikes[index].Date.Day);
            //this.textBoxYear.Text = Convert.ToString(this.ListOfBikes[index].Date.Year);
            //this.comboBoxSuspensionType.Text = Convert.ToString(this.ListOfBikes[index].Suspension);
            //this.textBoxSeatHeight.Text = Convert.ToString(this.ListOfBikes[index].RoadBike.SeatHeight);

            //this.textBoxNumber.Text = Convert.ToString(this.ListOfMountainBikes[index2].SerialNumber);
            //this.textBoxMake.Text = this.ListOfMountainBikes[index2].Make;
            //this.textBoxSpeed.Text = Convert.ToString(this.ListOfMountainBikes[index2].Speed);
            //this.comboBoxColor.Text = Convert.ToString(this.ListOfMountainBikes[index2].Color);
            //this.textBoxMonth.Text = Convert.ToString(this.ListOfMountainBikes[index2].Date.Month);
            //this.textBoxDay.Text = Convert.ToString(this.ListOfMountainBikes[index2].Date.Day);
            //this.textBoxYear.Text = Convert.ToString(this.ListOfMountainBikes[index2].Date.Year);
            //this.textBoxSeatHeight.Text = Convert.ToString(this.ListOfMountainBikes[index2].SeatHeight);
        }

        private void buttonPrintMountainBike_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();
            if (ListOfBikes.Count > 0)
            {
                foreach (Bike member in ListOfBikes)
                {
                    if (member is MountainBike)
                    {
                        MountainBike mountainBike = (MountainBike)member;
                        this.listBoxBikes.Items.Add(mountainBike);
                    }
                }
            }
            else { MessageBox.Show("NO DATA in the list"); }
        }

        private void buttonPrintRoadBike_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();
            if (ListOfBikes.Count > 0)
            {
                foreach (Bike member in ListOfBikes)
                {
                    if (member is RoadBike)
                    {
                        RoadBike roadBike = (RoadBike)member;
                        this.listBoxBikes.Items.Add(roadBike);
                    }
                }
            }
            else { MessageBox.Show("NO DATA in the list"); }
        }

        private void buttonPrintElectricBike_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();
            if (ListOfBikes.Count > 0)
            {
                foreach (Bike member in ListOfBikes)
                {
                    if (member is ElectricBike)
                    {
                        ElectricBike electricBike = (ElectricBike)member;
                        this.listBoxBikes.Items.Add(electricBike);
                    }
                }
            }
            else { MessageBox.Show("NO DATA in the list"); }
        }


        private void buttonRemove_Click(object sender, EventArgs e)
        {
            bool isFound = false;
            bool isFound2 = false;
            bool isFound3 = false;
            RoadBike roadBikeToRemove = new RoadBike();
            MountainBike mountainBikeToRemove = new MountainBike();
            ElectricBike electricBikeToRemove = new ElectricBike();
            foreach (RoadBike item in ListOfRoadBikes)
            {
                if (item.SerialNumber == Convert.ToInt32(this.textBoxKey.Text))
                {
                    roadBikeToRemove = item;
                    isFound = true; break;
                }
            }
            foreach (MountainBike item in ListOfMountainBikes)
            {
                if (item.SerialNumber == Convert.ToInt32(this.textBoxKey.Text))
                {
                    mountainBikeToRemove = item;
                    isFound2 = true; break;
                }
            }
            foreach (ElectricBike item in ListOfElectricBike)
            {
                if (item.SerialNumber == Convert.ToInt32(this.textBoxKey.Text))
                {
                    electricBikeToRemove = item;
                    isFound3 = true; break;
                }
            }
            if (isFound)
            {
                MessageBox.Show("Bike " + this.textBoxKey.Text + " deleted");
                this.ListOfBikes.Remove(roadBikeToRemove);
            }
            else if (isFound2)
            {
                MessageBox.Show("Bike " + this.textBoxKey.Text + " deleted");
                this.ListOfBikes.Remove(mountainBikeToRemove);
            }
            else if (isFound3)
            {
                MessageBox.Show("Bike " + this.textBoxKey.Text + " deleted");
                this.ListOfBikes.Remove(electricBikeToRemove);
            }
            else
            {
                MessageBox.Show("Bike " + this.textBoxKey.Text + " not found in the bike list");
            }
            this.listBoxBikes.Items.Clear();
        }

        public void DisplayListViewBikes(List<Bike> ListOfBikes)
        {
            listViewBikes.Items.Clear();

            if (this.ListOfBikes2.Count > 0)
            {
                foreach (Bike aBike in this.ListOfBikes2)
                {
                    ListViewItem anItem = new ListViewItem(Convert.ToString(aBike.SerialNumber)); //It the key

                    //add the other fields
                    anItem.SubItems.Add(aBike.Make);
                    anItem.SubItems.Add(Convert.ToString(aBike.Speed));
                    anItem.SubItems.Add(Convert.ToString(aBike.Color));
                    anItem.SubItems.Add(Convert.ToString(aBike.Date.Month));
                    anItem.SubItems.Add(Convert.ToString(aBike.Date.Day));
                    anItem.SubItems.Add(Convert.ToString(aBike.Date.Year));
                    //Add the item to the collection Items of the listViewPlayers
                    listViewBikes.Items.Add(anItem);
                }
            }
            else
            {
                MessageBox.Show("...NO DATA in RAM.....");
            }

        }

        private void buttonShowListView_Click(object sender, EventArgs e)
        {
            DisplayListViewBikes(ListOfBikes);
        }

        private void buttonWriteToBinaryFile_Click(object sender, EventArgs e)
        {
            FileHandler.WriteToSerializedFile(ListOfBikes);
        }

        private void buttonReadFromBinaryFile_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();
            this.ListOfBikes.Clear();

            ListOfBikes = FileHandler.ReadFromSerializedFile();

            if (ListOfBikes.Count > 0)
            {
                foreach (Bike record in ListOfBikes)
                {
                    this.listBoxBikes.Items.Add(record);
                }
            }
            else MessageBox.Show("NO DATA in PHYSICAL FILE");

        }
        //private bool validator()
        //{
        //    if (Validator.noData(this.textBoxNumber.Text) == false)
        //    {
        //        MessageBox.Show("Serial Number cannot be empty");
        //        return false;
        //    }

        //    else if (Validator.dataLong(this.textBoxNumber.Text) == false)
        //    {
        //        MessageBox.Show("Invalid Serial Number");
        //        return false;
        //    }

        //    else if (this.comboBoxColor.Text == EnumColor.Undefined.ToString())
        //    {
        //        MessageBox.Show("Please select a bike color");
        //        return false;
        //    }

        //    else if (this.comboBoxBikeType.Text == EnumBikeType.Undefined.ToString())
        //    {
        //        MessageBox.Show("Please select a bike type");
        //        return false;
        //    }

        //    else if (Validator.noData(this.textBoxMake.Text) == false)
        //    {
        //        MessageBox.Show("Make cannot be empty");
        //        return false;
        //    }

        //    else if (this.comboBoxBikeType.Text == EnumBikeType.Undefined.ToString())
        //    {
        //        MessageBox.Show("Please select a bike type");
        //        return false;
        //    }

        //    else if (Validator.noData(this.textBoxSpeed.Text) == false)
        //    {
        //        MessageBox.Show("Please input a bike speed");
        //        return false;
        //    }

        //    else if (Validator.dataDouble(this.textBoxSpeed.Text) == false)
        //    {
        //        MessageBox.Show("Invalid speed value");
        //        return false;
        //    }

        //    else if (this.comboBoxBikeType.Text == "MountainBike")
        //    {
        //        if (Validator.noData(this.textBoxSeatHeight.Text) == false)
        //        {
        //            MessageBox.Show("Seat Height cannot be empty");
        //            return false;
        //        }

        //        else if (Validator.dataDouble(this.textBoxSeatHeight.Text) == false)
        //        {
        //            MessageBox.Show("Seat Height is not a number");
        //            return false;
        //        }
        //        else
        //            return true;
        //    }

        //    else if (this.comboBoxBikeType.Text == "RoadBike")
        //    {
        //        if (Validator.noData(this.textBoxGroundHeight.Text) == false)
        //        {
        //            MessageBox.Show("Height From Ground cannot be empty");
        //            return false;
        //        }

        //        else if (Validator.dataDouble(this.textBoxGroundHeight.Text) == false)
        //        {
        //            MessageBox.Show("Height From Ground is not a number");
        //            return false;
        //        }
        //        else
        //            return true;
        //    }
        //    else if (this.comboBoxBikeType.Text == "RoadBike")
        //    {
        //        if (this.comboBoxSuspensionType.Text == EnumSuspension.Undefined.ToString())
        //        {
        //            MessageBox.Show("Please select a bike suspension");
        //            return false;
        //        }
        //        else
        //            return true;
        //    }
        //    else
        //        return true;
        //}

    }
}
