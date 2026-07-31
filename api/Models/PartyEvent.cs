using api.Models.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;

namespace api.Models
{
    public class PartyEvent : BaseEntity
    {
        public User User {get;set;}
        public Guid UserId {get;set;}
        public DateTime EndAt {get;set;} = DateTime.UtcNow.AddYears(1); //Po tym czasie nie mozna wchodzic na event/[id czyli przegladac zdjęc dla pyblicznosci]
        public DateTime? StoppedAt {get;set;} //ten czas to czas kiedy mozna wrzucac zdjecia jezeli jest juz po stoppedAt nei mozna wrzucac zdjęc czas nalicza się po wrzuceniu piewrszych 10 zdjęć
        public Guid PackageId {get;set;}
        public Package Package {get;set;}
        public string Name {get;set;}
        public string QrUrl {get;set;}
        public EventEnum Type {get;set;}
        public EventStatusEnum Status {get;set;}
        public List<Media> Medias {get;set;} = new List<Media>();
        public string? Password {get;set;}
        public bool IsPassword {get;set;} = false;
        public bool IsOpen {get;set;} = false;
        public int Limit {get;set;} // LIMIT ZDJĘC
        public int MaxDays {get;set;} // PRZEZ ILE DNI MOŻNA DODAWAĆ
        public int MaxViewDays {get;set;} // MAKSYMLANA LICZBA DNI PRZEGLĄDANIA 
        public int MediasLength {get;set;} =0; //liczba zdjęc
        public bool IsVideoAccepted {get;set;} // CZY MOŻNA VIDEŁO

        
    }
}