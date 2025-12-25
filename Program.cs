using System;

namespace sil
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.WriteLine("");
            static void Typewrite(string message)
            {
                for (int i=0; i<message.Length;i++)
                {
                    Console.Write(message[i]);
                    System.Threading.Thread.Sleep(50);
                }
            }
            slipi:
            Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
            Console.WriteLine("");
            Console.WriteLine("                     ████████╗██╗░█████╗░░░░░░░████████╗██████╗░░█████╗░██╗███╗░░██╗");
            Console.WriteLine("                     ╚══██╔══╝██║██╔══██╗░░░░░░╚══██╔══╝██╔══██╗██╔══██╗██║████╗░██║");
            Console.WriteLine("                     ░░░██║░░░██║██║░░╚═╝█████╗░░░██║░░░██████╔╝███████║██║██╔██╗██║");
            Console.WriteLine("                     ░░░██║░░░██║██║░░██╗╚════╝░░░██║░░░██╔══██╗██╔══██║██║██║╚████║");
            Console.WriteLine("                     ░░░██║░░░██║╚█████╔╝░░░░░░░░░██║░░░██║░░██║██║░░██║██║██║░╚███║");
            Console.WriteLine("                     ░░░╚═╝░░░╚═╝░╚════╝░░░░░░░░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝╚═╝░░╚══╝");
            Console.WriteLine("");
            Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");

            Console.WriteLine("");
            string akun, nama1="", ktp1, sandi, email="";
            int[] saldo={rnd.Next(45, 200)*1000};
            int saldo1=0, pin;
            double sisa, isi, saldo2;

            
            Typewrite("Apakah Anda Sudah Memiliki Akun? ");
            Console.WriteLine("");
            Console.WriteLine("1. Sudah > Masuk");
            Console.WriteLine("2. Belum > Buat Akun");
            Console.WriteLine("");
            Console.Write("Jawaban Anda: ");
            akun=Console.ReadLine();
            Console.Clear();

            

            if (akun=="1"||akun=="Sudah"||akun=="sudah"||akun=="SUDAH")
            {
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("                                                     MASUK");
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("");
                Typewrite("Nama Lengkap: ");
                nama1=Console.ReadLine();
                Typewrite("Email     : ");
                email=Console.ReadLine();
                Typewrite("NIK/No KTP: ");
                ktp1=Console.ReadLine();
                Typewrite("Kata Sandi: ");
                sandi=Console.ReadLine();
                Console.Clear();

                if (((nama1=="Silfi Nur Aini")||(nama1=="silfi nur aini")||(nama1=="SILFI NUR AINI"))&&(ktp1=="085282240150")&&(sandi=="12345")&&(email=="slipi@gmail.com")){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                    ▀█▀ █ █▀▀ ▄▄ ▀█▀ █▀█ ▄▀█ █ █▄░█");
                    Console.WriteLine("                                    ░█░ █ █▄▄ ░░ ░█░ █▀▄ █▀█ █ █░▀█");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
   
                    Typewrite(nama1);
                    Console.WriteLine("");
                    Typewrite("Saldo: " + saldo[0]);
                    Console.WriteLine("");
                }
                else if ((nama1=="Anazri Eriyani"||nama1=="anazri eriyani"||nama1=="ANAZRI ERIYANI")&&(ktp1=="089656102000")&&(sandi=="12356")&&(email=="nasri@gmail.com")){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                    ▀█▀ █ █▀▀ ▄▄ ▀█▀ █▀█ ▄▀█ █ █▄░█");
                    Console.WriteLine("                                    ░█░ █ █▄▄ ░░ ░█░ █▀▄ █▀█ █ █░▀█");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Typewrite(nama1);
                    Console.WriteLine("");
                    Typewrite("Saldo: " + saldo[0]);
                    Console.WriteLine("");
                }
                else {
                    Typewrite("Maaf, data yang Anda masukkan tidak sesuai.");
                    Console.WriteLine("");
                    Typewrite("Tekan Enter untuk kembali ke laman awal.");
                    Console.ReadKey();
                    Console.Clear();
                    goto slipi;
                }
            }

            else if (akun=="2"||akun=="Belum"||akun=="belum"||akun=="BELUM"){
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("                                                  BUAT AKUN");
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("");
                Typewrite("Nama Lengkap: ");
                nama1=Console.ReadLine();
                Typewrite("Email       : ");
                email=Console.ReadLine();
                Typewrite("No Identitas: ");
                ktp1=Console.ReadLine();
                Typewrite("Kata Sandi   : ");
                sandi=Console.ReadLine();

                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("                                     ▀█▀ █ █▀▀ ▄▄ ▀█▀ █▀█ ▄▀█ █ █▄░█");
                Console.WriteLine("                                     ░█░ █ █▄▄ ░░ ░█░ █▀▄ █▀█ █ █░▀█");
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Typewrite(nama1);
                Console.WriteLine("");
                Typewrite("Saldo: " + saldo1);
                Console.WriteLine("");
                Console.WriteLine("");

            }

            Console.WriteLine("");
            Typewrite("Pilih Salah Satu: ");
            Console.WriteLine("");
            Console.WriteLine("1. Beli Tiket");
            Console.WriteLine("2. Keluar");
            Console.WriteLine("");
            Console.Write("Pilihan Anda: ");
            string pil;
            pil=(Console.ReadLine());
            Console.Clear();

            if(pil=="1"||pil=="Beli Tiket"||pil=="beli tiket"||pil=="BELI TIKET")
            {
                string nama, ktp, vaksin1, vaksin2, pil1, pil2;
                string[] kelas={"Ekonomi", "Bisnis", "Eksekusif"};
                string[] ekonomi={"PASUNDAN (Bandung-Jakarta)(Jakarta-Bandung)", "PERUM (Cimahi-Tasik)(Tasik-Cimahi)", "KUTO JAYA (Padalarang-Garut)(Garut-Padalarang)"};
                string[] bisnis={"THOMAS (Bandung-Yogyakarta)(Yogyakarta-Bandung)", "PERCY (Yogyakarta-Cilacap)(Cilacap-Yogyakarta)", "JAMES (Solo-Bandung)(Bandung-Solo)"};
                string[] eksekutif={"CHARLO (Jakarta-Surabaya)(Surabaya-Jakarta)", "ZET (Cimahi-Purworejo)(Purworejo-Cimahi)", "AXXEL (Jakarta-Yogyakarta)(Yogyakarta-Jakarta)"};
                int pasundan=25000, perum=40000, kutojaya=45000, thomas=80000, percy=90000, james=125000, charlo=380000, zet=180000, axxel=300000;
                string[] keberangkatan1={"7.00", "7.30", "9.00", "6.00", "8.00","6. 30", "10.00", "8.30", "9.30"};
                string[] tiba1={"8.00", "9.30", "12.00", "14.00", "10.30", "10.00", "19.00","17.00", "18.30"};
                string[] keberangkatan2={"16.00", "15.00", "17.00", "17.30", "16.30", "15.30", "18.00", "14.30", "14.40"};
                string[] tiba2={"17.00", "17.30", "20.00", "00.00", "19.00", "19.30", "23.00", "23.30", "22.30"};
                string keberangkatan3, kursi, berangkat, pulang, tanggal2, rumah;
                int tanggal, menu1=0, jenis=0;
                double total=0;

                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("                                                  BELI TIKET");
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("");
                Typewrite("Masukkan nama Anda\t\t: ");
                nama= Convert.ToString(Console.ReadLine());
                Console.WriteLine("");

                Typewrite("Masukkan nomor identitas\t: ");
                ktp= (Console.ReadLine());
                Console.WriteLine("");

                Typewrite("Masukkan alamat rumah\t\t: ");
                rumah= (Console.ReadLine());
                Console.WriteLine("");


                Typewrite("Masukkan tanggal pemesanan\t: ");
                tanggal2= (Console.ReadLine());
                Console.WriteLine("");
                Console.Clear();
          
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("                                    (*Jawab dengan SUDAH atau BELUM)");
                Console.WriteLine("");
                Console.WriteLine("");
                
                vaksin:
                Typewrite("Apakah sudah suntik Vaksin ke-1? ");
                vaksin1=Convert.ToString(Console.ReadLine());
                Console.WriteLine("");

                if (vaksin1=="sudah" || vaksin1=="SUDAH")
                {
                    Typewrite("Apakah sudah suntik Vaksin ke-2? ");
                    vaksin2=Convert.ToString(Console.ReadLine());
                    Console.Clear();

                    if(vaksin2=="sudah" || vaksin2=="SUDAH"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                       PILIHAN KELAS KERETA API ");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("1. " + kelas [0]);
                    Console.WriteLine("");
                    Typewrite("2. " + kelas [1]);
                    Console.WriteLine("");
                    Typewrite("3. " + kelas [2]);

                    Console.WriteLine("");
                    Console.WriteLine(" ");
                    Console.Write("Pilih kelas kereta api: ");
                    pil1=Console.ReadLine();
                    Console.Clear();

                    if (pil1=="1" || pil1 == "ekonomi" || pil1=="EKONOMI")
                    {
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                         TIKET KERETA YANG TERSEDIA");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("- " + ekonomi [0]+"\t: Rp."+ pasundan);
                    Console.WriteLine("");
                    Typewrite("- " + ekonomi [1]+"\t\t: Rp."+ perum);
                    Console.WriteLine("");
                    Typewrite("- " + ekonomi [2]+": Rp."+ kutojaya);
                    }

                else if(pil1=="2" || pil1=="bisnis" || pil1=="BISNIS")
                    {
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                         TIKET KERETA YANG TERSEDIA");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("- " + bisnis [0]+" : Rp."+ thomas);
                    Console.WriteLine("");
                    Typewrite("- " + bisnis [1]+" : Rp."+ percy);
                    Console.WriteLine("");
                    Typewrite("- " + bisnis [2]+"\t\t : Rp."+ james);
                    }

                else if(pil1=="3" || pil1=="eksekutif" || pil1=="EKSEKUTIF") 
                    {
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                         TIKET KERETA YANG TERSEDIA");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("- " + eksekutif [0]+"\t: Rp."+ charlo);
                    Console.WriteLine("");
                    Typewrite("- " + eksekutif [1]+"\t: Rp."+ zet);
                    Console.WriteLine("");
                    Typewrite("- " + eksekutif [2]+": Rp."+ axxel);
                    }
                Console.WriteLine(" ");
                Console.WriteLine("");
                Console.Write("Pilih kereta api: ");
                pil2=Console.ReadLine();
                Console.WriteLine("");

                if (pil2=="pasundan" || pil2=="PASUNDAN"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");

                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[0] + "-" + tiba1[0]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[0] + "-" + tiba2[0]);
                    jenis+=pasundan;
                }
                else if (pil2=="perum" || pil2=="PERUM"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[1] + "-" + tiba1[1]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[1] + "-" + tiba2[1]);
                    jenis+=perum;
                }
                else if (pil2=="kuto jaya" || pil2=="KUTO JAYA"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[2] + "-" + tiba1[2]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[2] + "-" + tiba2[2]);
                    jenis+=kutojaya;
                }
                else if (pil2=="thomas" || pil2=="THOMAS"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[3] + "-" + tiba1[3]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[3] + "-" + tiba2[3]);
                    jenis+=thomas;
                }
                else if (pil2=="percy" || pil2=="PERCY"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[4] + "-" + tiba1[4]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[4] + "-" + tiba2[4]);
                    jenis+=percy;
                }
                else if (pil2=="james" || pil2=="JAMES"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[5] + "-" + tiba1[5]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[5] + "-" + tiba2[5]);
                    jenis+=james;
                }
                else if (pil2=="charlo" || pil2=="CHARLO"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[6] + "-" + tiba1[6]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[6] + "-" + tiba2[6]);
                    jenis+=charlo;
                }
                else if (pil2=="zet" || pil2=="ZET"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");

                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[7] + "-" + tiba1[7]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[7] + "-" + tiba2[7]);
                    jenis+=zet;
                }
                else if (pil2=="axxel" || pil2=="AXXEL"){
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                    Console.WriteLine("                                           JAM KEBERANGKATAN");
                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");

                    Console.WriteLine("");
                    Typewrite("Keberangkatan pagi: " + keberangkatan1[8] + "-" + tiba1[8]);
                    Console.WriteLine("");
                    Typewrite("Keberangkatan sore: " + keberangkatan2[8] + "-" + tiba2[8]);
                    jenis+=axxel;
                }
                
                Console.WriteLine("");
                Console.WriteLine("");
                Console.Write("Pilih keberangkatan: ");
                keberangkatan3=Console.ReadLine();
                Console.WriteLine("");
                Console.Clear();


                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("");
                Typewrite("Tanggal keberangkatan: ");
                tanggal=Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("");
                Typewrite("Stasiun keberangkatan: ");
                berangkat=Console.ReadLine();
                Console.WriteLine("");
                Typewrite("Stasiun ketibaan     : ");
                pulang=Console.ReadLine();

                Console.WriteLine("");
                Typewrite("Pilih tempat duduk   : ");
                kursi=Console.ReadLine();
                Console.Clear();

                Typewrite("════════════════════════════════════════ PEMESANAN BERHASIL ═════════════════════════════════════════════════");
                Console.Clear();

                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("                                       ▀█▀ █ █▀▀ ▄▄ █▀▀ █▀█ █▀█ █▀▄");
                Console.WriteLine("                                       ░█░ █ █▄▄ ░░ █▀░ █▄█ █▄█ █▄▀");
                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("");

                Typewrite("SELAMAT DATANG DI TIC-FOOD!");
                Console.WriteLine("");
                Typewrite("Disini kami menyediakan banyak jenis makanan ringan, makanan berat, dan juga aneka minuman.");
                Console.WriteLine("");
                Typewrite("Rasanya dijamin enak dan sudah pasti nikmat, apalagi dinikmati ketika perut lapar selama perjalanan nanti!");
                Console.WriteLine("");
                Console.WriteLine("");
                Typewrite("Ada banyak banget menu menarik, loh.. >//<");
                Console.WriteLine("");
                Typewrite("Apakah kamu tertarik untuk memesan makanan di Tic-Food? ");
                Console.WriteLine("");
                Typewrite("*Jawab dengan YA atau TIDAK.");
                Console.WriteLine("");
                string mam= Console.ReadLine();
                Console.Clear();

                int A1=40000, A2=35000, A3=45000, B1=50000, B2=60000, B3=55000;
                if(mam=="ya"||mam=="Ya"||mam=="YA")
                {
                    if(keberangkatan3=="pagi"||keberangkatan3=="PAGI")
                    {
                        Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                        Console.WriteLine("                                       ▀█▀ █ █▀▀ ▄▄ █▀▀ █▀█ █▀█ █▀▄");
                        Console.WriteLine("                                       ░█░ █ █▄▄ ░░ █▀░ █▄█ █▄█ █▄▀");
                        Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                        Console.WriteLine("");

                        Typewrite("Untuk keberangkatan pagi, kami memberi rekomendasi paket menu sebagai berikut: ");
                        Console.WriteLine("");
                        Console.WriteLine("");
                        Console.WriteLine("Menu Sarapan Pagi: ");
                        Console.WriteLine("A1. Nasi Goreng + Cheese Roll + Es Teh = Rp" + A1);
                        Console.WriteLine("A2. Bubur Ayam + Risol Mayo + Jus Buah = Rp" + A2 );
                        Console.WriteLine("A3. Salad + Dim Sum + Es Lemon = Rp" + A3 );
                    }
                    if(keberangkatan3=="sore"||keberangkatan3=="SORE")
                    {
                         Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                        Console.WriteLine("                                       ▀█▀ █ █▀▀ ▄▄ █▀▀ █▀█ █▀█ █▀▄");
                        Console.WriteLine("                                       ░█░ █ █▄▄ ░░ █▀░ █▄█ █▄█ █▄▀");
                        Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                        Console.WriteLine("");

                        Typewrite("Untuk keberangkatan sore, kami memberi rekomendasi sebagai berikut: ");
                        Console.WriteLine("");
                        Console.WriteLine("");
                        Console.WriteLine("Menu Makan Berat: ");
                        Console.WriteLine("B1. Chicken Katsu + Salad Buah + Es Teh = Rp" + B1 );
                        Console.WriteLine("B2. Udang Asam Manis+Bakso Tahu+Es Kopi Latte Rp" + B2 );
                        Console.WriteLine("B3. Ayam Suwir Kemangi + Bakso Bakar + Es Jeruk : Rp" + B3 );
                    }
                    Console.WriteLine("");
                        Console.Write("Masukkan kode menu yang Anda inginkan: ");
                        string menu=Console.ReadLine();
                        switch (menu.ToUpper())
                        {
                            case "A1":
                              menu+=A1;
                              break;
                            case "A2":
                              menu+=A2;
                              break;
                            case "A3":
                              menu+=A3;
                              break;
                            case "B1":
                              menu+=B1;
                              break;
                            case "B2":
                              menu+=B2;
                              break;
                            case "B3":
                              menu+=B3;
                              break;
                        }
                }
                        Console.Clear(); 

                        ///total akhir
                                    total+=menu1+jenis;  
                                    Console.WriteLine("Total          : " + total);
                                    if (tanggal>=28&&tanggal<=31)
                                    {
                                        total*=0.9;
                                        Console.WriteLine("Total Didiskon : " + total);
                                    }
                                    Console.WriteLine("");
                                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                    Console.WriteLine("                                              Metode Pembayaran");
                                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                    Console.WriteLine("");
                                    Typewrite("Saldo: " + saldo[0]);
                                    Console.WriteLine("");
                                    Console.WriteLine("1. TicPay");
                                    Console.WriteLine("2. Cash");
                                    Console.WriteLine("");
                                    Console.Write("Pilih metode pembayaran: ");
                                    string pembayaran=Console.ReadLine();
                                    Console.Clear();

                                    if(pembayaran=="1"||pembayaran=="ticpay"||pembayaran=="TICPAY"){
                                            Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                            Console.WriteLine("                                         ▀█▀ █ █▀▀ ▄▄ █▀█ ▄▀█ █▄█");
                                            Console.WriteLine("                                         ░█░ █ █▄▄ ░░ █▀▀ █▀█ ░█░");
                                            Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                            Console.WriteLine("");
                                            Typewrite("Saldo: " + saldo[0]);
                                            Console.WriteLine("");
                                            Typewrite("Total: " + total);
                                            Console.WriteLine("");
                                            pin:
                                            Console.Write("Masukkan PIN: ");
                                            pin=Convert.ToInt32(Console.ReadLine());
                                            Console.Clear();
                                            if(pin==12345)
                                            {
                                            sisa=(saldo[0]-total);
                                            Typewrite("Saldo Anda sekarang: Rp" + sisa);
                                            
                                            if(sisa<0)
                                            {
                                                Console.WriteLine("");
                                                Typewrite("══════════════════════════════════════ MAAF SALDO ANDA KURANG ═══════════════════════════════════════════");
                                                Console.Clear();
                                                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                                Console.WriteLine("                                           METODE PEMBAYARAN LANJUTAN");
                                                Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                                Console.WriteLine("");
                                                Typewrite("1. Isi Saldo");
                                                Console.WriteLine("");
                                                Typewrite("2. Cash");
                                                Console.WriteLine("");
                                                Console.WriteLine("");
                                                Console.Write("Masukkan pilihan Anda: ");
                                                string pil3=Console.ReadLine();
                                                Console.WriteLine("");
                                                Console.WriteLine("");
                                                Console.Clear();


                                                if(pil3=="1"||pil3=="isi saldo"||pil3=="ISI SALDO")
                                                {
                                                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                                    Console.WriteLine("                                               Isi Saldo");
                                                    Console.WriteLine("═════════════════════════════════════════════════════════════════════════════════════════════════════════════");
                                                    Console.WriteLine("");
                                                    Typewrite("Masukkan nominal: Rp ");
                                                    isi=Convert.ToInt32(Console.ReadLine());
                                                    Console.WriteLine("");


                                                    saldo2=(sisa+isi);
                                                    Typewrite("Saldo Anda sekarang: Rp" + saldo2);
                                                    Typewrite(" ");
                                                    Typewrite(" ");
                                                    Typewrite(" ");
                                            
                                                    Console.Clear();

                                                    
                                                    Console.Write("Melanjutkan pembayaran");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Melanjutkan pembayaran");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Melanjutkan pembayaran");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    
                                                    Typewrite("═══════════════════════════════════════ SELAMAT, PEMBAYARAN BERHASIL! ═══════════════════════════════════════");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░████████╗██╗░█████╗░██╗░░██╗███████╗████████╗               ║");
                                                    Console.WriteLine("║                ██╔════╝░░░░░░╚══██╔══╝██║██╔══██╗██║░██╔╝██╔════╝╚══██╔══╝               ║");
                                                    Console.WriteLine("║                █████╗░░█████╗░░░██║░░░██║██║░░╚═╝█████═╝░█████╗░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ██╔══╝░░╚════╝░░░██║░░░██║██║░░██╗██╔═██╗░██╔══╝░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░░░░██║░░░██║╚█████╔╝██║░╚██╗███████╗░░░██║░░░               ║");
                                                    Console.WriteLine("║                ╚══════╝░░░░░░░░░╚═╝░░░╚═╝░╚════╝░╚═╝░░╚═╝╚══════╝░░░╚═╝░░░               ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Nama  : " + String.Format("{0, -20}", nama1) + "                                                            ║");
                                                    Console.WriteLine("║  Alamat: " + String.Format("{0, -10}", rumah) + "                                                                      ║");
                                                    Console.WriteLine("║  Email : " + String.Format("{0, -15}", email) + "                                                                 ║");
                                                    Console.WriteLine("║  Tanggal Pemesanan: " + String.Format("{0, -2}", tanggal2) + "                                                                   ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▀█ ░░█ ▄▀█ █░░ ▄▀█ █▄░█ ▄▀█ █▄░█                 ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █▀▄ █▄█ █▀█ █▄▄ █▀█ █░▀█ █▀█ █░▀█                 ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan: " + String.Format("{0, -2}", tanggal) + "                                                               ║");
                                                    Console.WriteLine("║  Nama Kereta          : " + String.Format("{0, -9}", pil2) + "                                                        ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api: " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                               ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) + "                                                  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▄░█ █░█ █▀▄▀█ █▀█ ▄▀█ █▄░█ █▀▀                   ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █░▀█ █▄█ █░▀░█ █▀▀ █▀█ █░▀█ █▄█                   ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");                                                
                                                    Console.WriteLine("║  Nama Penumpang : " + String.Format("{0, -20}", nama) + "                                                   ║");
                                                    Console.WriteLine("║  Nomor Identitas: " + String.Format("{0, -12}", ktp) + "                                                           ║");
                                                    Console.WriteLine("║  Kelas          : " + String.Format("{0, -9}", kelas) + "                                                              ║");
                                                    Console.WriteLine("║  Tempat Duduk   : " + String.Format("{0, -8}", kursi) + "                                                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════════╝");

                                                    Console.WriteLine("");
                                                    Typewrite("(*Ketik Enter untuk scan barcode.)");
                                                    Console.ReadKey();
                                                    Console.Clear();

                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                   ████████╗██╗░█████╗░░░░░░░██╗░░██╗░█████╗░██╗                             ║");
                                                    Console.WriteLine("║                                   ╚══██╔══╝██║██╔══██╗░░░░░░██║░██╔╝██╔══██╗██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░╚═╝█████╗█████═╝░███████║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░██╗╚════╝██╔═██╗░██╔══██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║╚█████╔╝░░░░░░██║░╚██╗██║░░██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░╚═╝░░░╚═╝░╚════╝░░░░░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝                             ║");
                                                    Console.WriteLine("║  ═════════════════════════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║  Nama Penumpang/Name      : " + String.Format("{0, -20}", nama) + "                                                            ║");
                                                    Console.WriteLine("║  Nomor Identitas/Id Number: " + String.Format("{0, -12}", ktp) + "                                                                    ║");
                                                    Console.WriteLine("║  Kereta Api/Train         : " + String.Format("{0, -9}", pil2) + "                                                                       ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan    : " + String.Format("{0, -2}", tanggal) + "                                                                              ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api : " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                                                 ║");
                                                    Console.WriteLine("║  Tempat Duduk/Seat Number : " + String.Format("{0, -8}", kursi) + "                                                                        ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api/Eta  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) +  "                                                                 ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                BOARDING PASS                                                ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════════════════════════════════╝"); 
                                                }
                                                else if(pil3=="2"||pil3=="cash"||pil3=="CASH")
                                                {
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░████████╗██╗░█████╗░██╗░░██╗███████╗████████╗               ║");
                                                    Console.WriteLine("║                ██╔════╝░░░░░░╚══██╔══╝██║██╔══██╗██║░██╔╝██╔════╝╚══██╔══╝               ║");
                                                    Console.WriteLine("║                █████╗░░█████╗░░░██║░░░██║██║░░╚═╝█████═╝░█████╗░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ██╔══╝░░╚════╝░░░██║░░░██║██║░░██╗██╔═██╗░██╔══╝░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░░░░██║░░░██║╚█████╔╝██║░╚██╗███████╗░░░██║░░░               ║");
                                                    Console.WriteLine("║                ╚══════╝░░░░░░░░░╚═╝░░░╚═╝░╚════╝░╚═╝░░╚═╝╚══════╝░░░╚═╝░░░               ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Nama  : " + String.Format("{0, -20}", nama1) + "                                                            ║");
                                                    Console.WriteLine("║  Alamat: " + String.Format("{0, -10}", rumah) + "                                                                      ║");
                                                    Console.WriteLine("║  Email : " + String.Format("{0, -15}", email) + "                                                                 ║");
                                                    Console.WriteLine("║  Tanggal Pemesanan: " + String.Format("{0, -2}", tanggal2) + "                                                                   ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▀█ ░░█ ▄▀█ █░░ ▄▀█ █▄░█ ▄▀█ █▄░█                 ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █▀▄ █▄█ █▀█ █▄▄ █▀█ █░▀█ █▀█ █░▀█                 ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan: " + String.Format("{0, -2}", tanggal) + "                                                               ║");
                                                    Console.WriteLine("║  Nama Kereta          : " + String.Format("{0, -9}", pil2) + "                                                        ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api: " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                               ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) + "                                                  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▄░█ █░█ █▀▄▀█ █▀█ ▄▀█ █▄░█ █▀▀                   ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █░▀█ █▄█ █░▀░█ █▀▀ █▀█ █░▀█ █▄█                   ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");                                                
                                                    Console.WriteLine("║  Nama Penumpang : " + String.Format("{0, -20}", nama) + "                                                   ║");
                                                    Console.WriteLine("║  Nomor Identitas: " + String.Format("{0, -12}", ktp) + "                                                           ║");
                                                    Console.WriteLine("║  Kelas          : " + String.Format("{0, -9}", kelas) + "                                                              ║");
                                                    Console.WriteLine("║  Tempat Duduk   : " + String.Format("{0, -8}", kursi) + "                                                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════════╝");

                                                    Console.WriteLine("");
                                                    Typewrite("(*Ketik Enter untuk scan barcode.)");
                                                    Console.ReadKey();
                                                    Console.Clear();

                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                   ████████╗██╗░█████╗░░░░░░░██╗░░██╗░█████╗░██╗                             ║");
                                                    Console.WriteLine("║                                   ╚══██╔══╝██║██╔══██╗░░░░░░██║░██╔╝██╔══██╗██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░╚═╝█████╗█████═╝░███████║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░██╗╚════╝██╔═██╗░██╔══██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║╚█████╔╝░░░░░░██║░╚██╗██║░░██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░╚═╝░░░╚═╝░╚════╝░░░░░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝                             ║");
                                                    Console.WriteLine("║  ═════════════════════════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║  Nama Penumpang/Name      : " + String.Format("{0, -20}", nama) + "                                                            ║");
                                                    Console.WriteLine("║  Nomor Identitas/Id Number: " + String.Format("{0, -12}", ktp) + "                                                                    ║");
                                                    Console.WriteLine("║  Kereta Api/Train         : " + String.Format("{0, -9}", pil2) + "                                                                       ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan    : " + String.Format("{0, -2}", tanggal) + "                                                                              ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api : " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                                                 ║");
                                                    Console.WriteLine("║  Tempat Duduk/Seat Number : " + String.Format("{0, -8}", kursi) + "                                                                        ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api/Eta  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) +  "                                                                 ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                BOARDING PASS                                                ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════════════════════════════════╝"); 
                                                }

                                            }
                                            if (sisa>0)
                                               {
                                                    Typewrite("═══════════════════════════════════════ SELAMAT, PEMBAYARAN BERHASIL! ═══════════════════════════════════════");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    
                                                    Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░████████╗██╗░█████╗░██╗░░██╗███████╗████████╗               ║");
                                                    Console.WriteLine("║                ██╔════╝░░░░░░╚══██╔══╝██║██╔══██╗██║░██╔╝██╔════╝╚══██╔══╝               ║");
                                                    Console.WriteLine("║                █████╗░░█████╗░░░██║░░░██║██║░░╚═╝█████═╝░█████╗░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ██╔══╝░░╚════╝░░░██║░░░██║██║░░██╗██╔═██╗░██╔══╝░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░░░░██║░░░██║╚█████╔╝██║░╚██╗███████╗░░░██║░░░               ║");
                                                    Console.WriteLine("║                ╚══════╝░░░░░░░░░╚═╝░░░╚═╝░╚════╝░╚═╝░░╚═╝╚══════╝░░░╚═╝░░░               ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Nama  : " + String.Format("{0, -20}", nama1) + "                                                            ║");
                                                    Console.WriteLine("║  Alamat: " + String.Format("{0, -10}", rumah) + "                                                                      ║");
                                                    Console.WriteLine("║  Email : " + String.Format("{0, -15}", email) + "                                                                 ║");
                                                    Console.WriteLine("║  Tanggal Pemesanan: " + String.Format("{0, -2}", tanggal2) + "                                                                   ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▀█ ░░█ ▄▀█ █░░ ▄▀█ █▄░█ ▄▀█ █▄░█                 ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █▀▄ █▄█ █▀█ █▄▄ █▀█ █░▀█ █▀█ █░▀█                 ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan: " + String.Format("{0, -2}", tanggal) + "                                                               ║");
                                                    Console.WriteLine("║  Nama Kereta          : " + String.Format("{0, -9}", pil2) + "                                                        ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api: " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                               ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) + "                                                  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▄░█ █░█ █▀▄▀█ █▀█ ▄▀█ █▄░█ █▀▀                   ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █░▀█ █▄█ █░▀░█ █▀▀ █▀█ █░▀█ █▄█                   ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");                                                
                                                    Console.WriteLine("║  Nama Penumpang : " + String.Format("{0, -20}", nama) + "                                                   ║");
                                                    Console.WriteLine("║  Nomor Identitas: " + String.Format("{0, -12}", ktp) + "                                                           ║");
                                                    Console.WriteLine("║  Kelas          : " + String.Format("{0, -9}", kelas) + "                                                              ║");
                                                    Console.WriteLine("║  Tempat Duduk   : " + String.Format("{0, -8}", kursi) + "                                                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════════╝");

                                                    Console.WriteLine("");
                                                    Typewrite("(*Ketik Enter untuk scan barcode.)");
                                                    Console.ReadKey();
                                                    Console.Clear();

                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                   ████████╗██╗░█████╗░░░░░░░██╗░░██╗░█████╗░██╗                             ║");
                                                    Console.WriteLine("║                                   ╚══██╔══╝██║██╔══██╗░░░░░░██║░██╔╝██╔══██╗██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░╚═╝█████╗█████═╝░███████║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░██╗╚════╝██╔═██╗░██╔══██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║╚█████╔╝░░░░░░██║░╚██╗██║░░██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░╚═╝░░░╚═╝░╚════╝░░░░░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝                             ║");
                                                    Console.WriteLine("║  ═════════════════════════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║  Nama Penumpang/Name      : " + String.Format("{0, -20}", nama) + "                                                            ║");
                                                    Console.WriteLine("║  Nomor Identitas/Id Number: " + String.Format("{0, -12}", ktp) + "                                                                    ║");
                                                    Console.WriteLine("║  Kereta Api/Train         : " + String.Format("{0, -9}", pil2) + "                                                                       ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan    : " + String.Format("{0, -2}", tanggal) + "                                                                              ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api : " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                                                 ║");
                                                    Console.WriteLine("║  Tempat Duduk/Seat Number : " + String.Format("{0, -8}", kursi) + "                                                                        ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api/Eta  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) +  "                                                                 ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                BOARDING PASS                                                ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════════════════════════════════╝"); 
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("");
                                                Console.WriteLine("Maaf PIN yang Anda masukkan tidak sesuai.");
                                                Console.WriteLine("Tekan Enter untuk mengulang");
                                                Console.ReadKey();
                                                Console.Clear();
                                                goto pin;
                                            }
                                    
                            
                }
                else if(pembayaran=="2"||pembayaran=="cash"||pembayaran=="CASH")
                                                {
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Mohon tunggu, E Tiket sedang diproses");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░████████╗██╗░█████╗░██╗░░██╗███████╗████████╗               ║");
                                                    Console.WriteLine("║                ██╔════╝░░░░░░╚══██╔══╝██║██╔══██╗██║░██╔╝██╔════╝╚══██╔══╝               ║");
                                                    Console.WriteLine("║                █████╗░░█████╗░░░██║░░░██║██║░░╚═╝█████═╝░█████╗░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ██╔══╝░░╚════╝░░░██║░░░██║██║░░██╗██╔═██╗░██╔══╝░░░░░██║░░░               ║");
                                                    Console.WriteLine("║                ███████╗░░░░░░░░░██║░░░██║╚█████╔╝██║░╚██╗███████╗░░░██║░░░               ║");
                                                    Console.WriteLine("║                ╚══════╝░░░░░░░░░╚═╝░░░╚═╝░╚════╝░╚═╝░░╚═╝╚══════╝░░░╚═╝░░░               ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Nama  : " + String.Format("{0, -20}", nama1) + "                                                            ║");
                                                    Console.WriteLine("║  Alamat: " + String.Format("{0, -10}", rumah) + "                                                                      ║");
                                                    Console.WriteLine("║  Email : " + String.Format("{0, -15}", email) + "                                                                 ║");
                                                    Console.WriteLine("║  Tanggal Pemesanan: " + String.Format("{0, -2}", tanggal2) + "                                                                   ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▀█ ░░█ ▄▀█ █░░ ▄▀█ █▄░█ ▄▀█ █▄░█                 ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █▀▄ █▄█ █▀█ █▄▄ █▀█ █░▀█ █▀█ █░▀█                 ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan: " + String.Format("{0, -2}", tanggal) + "                                                               ║");
                                                    Console.WriteLine("║  Nama Kereta          : " + String.Format("{0, -9}", pil2) + "                                                        ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api: " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                               ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) + "                                                  ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║              █▀▄ ▄▀█ ▀█▀ ▄▀█   █▀█ █▀▀ █▄░█ █░█ █▀▄▀█ █▀█ ▄▀█ █▄░█ █▀▀                   ║");
                                                    Console.WriteLine("║              █▄▀ █▀█ ░█░ █▀█   █▀▀ ██▄ █░▀█ █▄█ █░▀░█ █▀▀ █▀█ █░▀█ █▄█                   ║");
                                                    Console.WriteLine("║  ══════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                          ║");                                                
                                                    Console.WriteLine("║  Nama Penumpang : " + String.Format("{0, -20}", nama) + "                                                   ║");
                                                    Console.WriteLine("║  Nomor Identitas: " + String.Format("{0, -12}", ktp) + "                                                           ║");
                                                    Console.WriteLine("║  Kelas          : " + String.Format("{0, -9}", kelas) + "                                                              ║");
                                                    Console.WriteLine("║  Tempat Duduk   : " + String.Format("{0, -8}", kursi) + "                                                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                 █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                               ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("║                                                                                          ║");
                                                    Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════════╝");

                                                    Console.WriteLine("");
                                                    Typewrite("(*Ketik Enter untuk scan barcode.)");
                                                    Console.ReadKey();
                                                    Console.Clear();

                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();
                                                    Console.Write("Memindai");
                                                    Typewrite(" . ");
                                                    Typewrite(". . ");
                                                    Typewrite(". . . ");
                                                    Console.Clear();

                                                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════════════════════════════════╗");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                   ████████╗██╗░█████╗░░░░░░░██╗░░██╗░█████╗░██╗                             ║");
                                                    Console.WriteLine("║                                   ╚══██╔══╝██║██╔══██╗░░░░░░██║░██╔╝██╔══██╗██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░╚═╝█████╗█████═╝░███████║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║██║░░██╗╚════╝██╔═██╗░██╔══██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░██║░░░██║╚█████╔╝░░░░░░██║░╚██╗██║░░██║██║                             ║");
                                                    Console.WriteLine("║                                   ░░░╚═╝░░░╚═╝░╚════╝░░░░░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝                             ║");
                                                    Console.WriteLine("║  ═════════════════════════════════════════════════════════════════════════════════════════════════════════  ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║  Nama Penumpang/Name      : " + String.Format("{0, -20}", nama) + "                                                            ║");
                                                    Console.WriteLine("║  Nomor Identitas/Id Number: " + String.Format("{0, -12}", ktp) + "                                                                    ║");
                                                    Console.WriteLine("║  Kereta Api/Train         : " + String.Format("{0, -9}", pil2) + "                                                                       ║");
                                                    Console.WriteLine("║  Tanggal Keberangkatan    : " + String.Format("{0, -2}", tanggal) + "                                                                              ║");
                                                    Console.WriteLine("║  Keberangkatan Kereta Api : " + String.Format("{0, -10}/{1, -4}", berangkat, keberangkatan1[0]) + "                                                                 ║");
                                                    Console.WriteLine("║  Tempat Duduk/Seat Number : " + String.Format("{0, -8}", kursi) + "                                                                        ║");
                                                    Console.WriteLine("║  Ketibaan Kereta Api/Eta  : " + String.Format("{0, -10}/{1, -4}", pulang, tiba1[0]) +  "                                                                 ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("║                                                BOARDING PASS                                                ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                          █▒░█░▒▒█░█▒█▒█▒░█░▒▒█░█▒█▒                                         ║");
                                                    Console.WriteLine("║                                                                                                             ║");
                                                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════════════════════════════════╝"); 
                                                }
                
                else {
                    Console.WriteLine("");
                    Console.WriteLine("Maaf, Anda tidak bisa melanjutkan pembelian.");
                    Console.WriteLine("Tekan Enter untuk mengulang");
                    Console.ReadKey();
                    Console.Clear();
                    goto vaksin;
                }
                }
                else {
                Console.WriteLine("");
                Console.WriteLine("Maaf, Anda tidak bisa melanjutkan pembelian.");
                Console.WriteLine("Tekan Enter untuk mengulang");
                Console.ReadKey();
                Console.Clear();
                goto vaksin;
                }


            }
            else {
                Console.WriteLine("");
                Console.WriteLine("Maaf, Anda tidak bisa melanjutkan pembelian.");
                Console.WriteLine("Tekan Enter untuk mengulang");
                Console.ReadKey();
                Console.Clear();
                goto vaksin;
                }
            

        }
        if(pil=="2"||pil=="keluar"||pil=="KELUAR"){
                Console.Clear();
                goto slipi;
            }
    }
}
}