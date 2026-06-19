using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    [Serializable]
    public abstract class Bike : IMovable
    {
        private long serialNumber;
        private string make;
        private double speed;
        private EnumColor color;
        private Date date;
        private EnumBikeType type;

        public long SerialNumber
        {
            get { return this.serialNumber; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsDigit(Convert.ToString(value)))
                {
                    this.serialNumber = value;
                }
                else
                {
                    //NotInRangeException nrex = new NotInRangeException();
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t Empty field is not accepted");
                    throw (nnex);
                }
            }
        }

        public string Make
        {
            get { return this.make; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) )
                {
                    this.make = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t Empty field is not accepted");
                    throw (nnex);
                }
            }
        }

        public double Speed
        {
            get { return this.speed; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsDigit(Convert.ToString(value)))
                {
                    this.speed = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t Empty field is not accepted");
                    throw (nnex);
                }
            }
        }

        public EnumColor Color
        {
            get { return this.color; }
            set { this.color = value; }
        }

        public Date Date
        {
            get { return this.date; }
            set { this.date = value; }
        }

        public EnumBikeType Type
        {
            get { return this.type; }
            set { this.type = value; }
        }

        public Bike()
        {
            this.serialNumber = 0;
            this.make = "Undefined";
            this.speed = 0.00;
            this.color = EnumColor.Undefined;
            this.date = new Date();
            this.type = EnumBikeType.Undefined;
        }

        public Bike(long serialNumber, string make, double speed, EnumColor color, EnumBikeType type)
        {
            this.serialNumber = serialNumber;
            this.make = make;
            this.speed = speed;
            this.color = color;
            this.type = type;
        }

        public Bike(long serialNumber, string make, double speed, EnumColor color, Date date, EnumBikeType type)
        {
            this.serialNumber = serialNumber;
            this.make = make;
            this.speed = speed;
            this.color = color;
            this.date = date;
            this.type = type;
        }
        public override string ToString()
        {
            string state;
            state = this.type + " | " + this.serialNumber + " | " + this.make + " | " + this.speed + " | " + this.color + " | " + this.date.ToString();
            return state;
        }
        public virtual string GetStringFormat()
        {
            string state;
            state = this.type + " | " + this.serialNumber + " | " + this.make + " | " + this.speed + " | " + this.color + " | " + this.date.ToString();
            return state;
        }

        public virtual double GetMaxSpeed()
        {
            speed = 20.00;
            return speed;
        }

        //public static Bike CreateInstance(EnumBikeType type)
        //{
        //    if (type == EnumBikeType.MountainBike)
        //        return new MountainBike();
        //    if (type == EnumBikeType.RoadBike)
        //        return new RoadBike();
        //}

        //public abstract double GetMaxSpeed();
        public abstract void SpeedUp(double newSpeed);
    }
}
