using System;
using DH.UIFramework.Observables;
using UnityEngine.Scripting;

namespace DH.Customer
{
    public class FormRecordModel : ObservableObject
    {
        private DateTime submitTime;

        [Preserve]
        public DateTime SubmitTime
        {
            get => submitTime;
            set => Set(ref submitTime,value);
        }
    }
}