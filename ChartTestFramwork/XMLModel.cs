using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ChartTestFramwork
{
    internal class XMLModel : IModelLocalData
    {
        private IModelECGDevice modelECGDevice;
        private IControllerECG controllerEKG;
        private IViewECG viewEKG;

        IViewECG IModelLocalData.ViewEKG { set => viewEKG = value; }
        IModelECGDevice IModelLocalData.ModelECGDevice { set => modelECGDevice = value; }
        IControllerECG IModelLocalData.ControllerECG { set => controllerEKG = value; }

        List<double> IModelLocalData.get24hData()
        {
            throw new NotImplementedException();
        }

        void IModelLocalData.saveLiveData(ECGValue aktuellerWert)
        {
            throw new NotImplementedException();
        }

        void IModelLocalData.set24hData(ECGValue aktuellerWert)
        {
            throw new NotImplementedException();
        }

        public XMLModel()
        {
            XDocument doc = new XDocument();

            new XElement("EKG",
                new XElement("MesswerteEKG",
                    new XElement("TimeStamp"),
                    new XElement("Wert")
                    )
                );
                
        }
    }
}
