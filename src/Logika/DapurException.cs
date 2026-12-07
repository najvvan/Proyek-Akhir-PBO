using System;

namespace DapurPecahan.Logika
{
    public abstract class DapurException : Exception
    {
        public string PesanRamah { get; }

        protected DapurException(string pesanTeknis, string pesanRamah)
            : base(pesanTeknis)
        {
            PesanRamah = pesanRamah;
        }
    }

    public class OperasiDapurTidakValidException : DapurException
    {
        public OperasiDapurTidakValidException(string pesanTeknis, string pesanRamah)
            : base(pesanTeknis, pesanRamah)
        {
        }
    }

    public class PecahanTidakValidException : DapurException
    {
        public PecahanTidakValidException(string pesanTeknis, string pesanRamah)
            : base(pesanTeknis, pesanRamah)
        {
        }
    }
}