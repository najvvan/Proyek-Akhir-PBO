using System;

namespace DapurPecahan.Logika
{
    public class PecahanTidakValidException : Exception
    {
        public string PesanEdukasi { get; }
        public string KodeKesalahan { get; }

        public PecahanTidakValidException(string pesanTeknis, string pesanEdukasi)
            : this(pesanTeknis, pesanEdukasi, "ERR_PECAHAN")
        {
        }

        public PecahanTidakValidException(string pesanTeknis, string pesanEdukasi, string kodeKesalahan)
            : base(pesanTeknis)
        {
            PesanEdukasi = pesanEdukasi;
            KodeKesalahan = kodeKesalahan;
        }
    }

    public class OperasiDapurTidakValidException : Exception
    {
        public string PesanEdukasi { get; }
        public string KodeKesalahan { get; }

        public OperasiDapurTidakValidException(string pesanTeknis, string pesanEdukasi)
            : this(pesanTeknis, pesanEdukasi, "ERR_DAPUR")
        {
        }

        public OperasiDapurTidakValidException(string pesanTeknis, string pesanEdukasi, string kodeKesalahan)
            : base(pesanTeknis)
        {
            PesanEdukasi = pesanEdukasi;
            KodeKesalahan = kodeKesalahan;
        }
    }
}