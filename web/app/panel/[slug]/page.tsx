"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { findFullEvent, getMyEvent,setPassword as setPasswordLib} from "@/lib/event";
import { EventDto, FullEventDto } from "@/types/event";
import { redirect, useParams, useRouter, usePathname } from "next/navigation";
import { useEffect, useState } from "react";
import Image from "next/image";
import { Geist } from "next/font/google";
import { FiCalendar, FiImage, FiPrinter, FiArrowRight } from "react-icons/fi";

const geistSans = Geist({
    subsets: ["latin"],
    variable: "--font-sans",
});

export default function Page(){
    const {slug:eventId} = useParams();
    const router = useRouter();
    const pathname = usePathname();
    const {token,user,isLoggedIn,loading,getValidToken} = UseAuthContext(); 
    const [event,setEvent] = useState<FullEventDto|null>(null);
    const [password,setPassword] = useState("");
    const buttonHandler = async () =>{
        const token = await getValidToken();
        if(token==null){
            return;
        }
        var res = await setPasswordLib(eventId as string,password,token);
        return;
    }
    const fetchEvent = async () =>{
        const token = await getValidToken();
        if(token==null){
            return;
        }
        const res = await findFullEvent(eventId as string,token as string);
        const eventRes :FullEventDto = res.data as FullEventDto;
        setEvent(eventRes);
        console.log(eventRes);
        if(res?.data==null){
        
        return redirect("/buy");
        } 
    }
    useEffect(() => {
        if(loading){
            return;
        }
        if(!eventId){
            redirect("/");
            return;
        }
        if(!token||!isLoggedIn){
            redirect("/");
            return;
        }
       
        
        fetchEvent();
    }, [isLoggedIn,loading]);

    const medias = ((event as any)?.medias ?? []).filter((m: any) => m.fileUrl);
    const previewMedias = medias.slice(-3).reverse();
    const isStopped = !!(event as any)?.stoppedAt;

    const formatDate = (value: string) => {
        try {
            return new Date(value).toLocaleDateString("pl-PL", {
                day: "2-digit",
                month: "2-digit",
                year: "numeric",
            });
        } catch {
            return value;
        }
    };
    
    return(<div className={`flex h-screen bg-[rgb(250,249,246)] ${geistSans.className}`}> 
    
        <NavPanel section="main" state={1} events={[]} selectedEvent={eventId as string}/> 
    
    
        <div className="flex-1 overflow-y-auto">
            
                <div className="max-w-3xl mx-auto p-6 sm:p-10 pt-20 sm:pt-10">

                    <div className="mb-8 flex items-center gap-3">
                        <div className="w-11 h-11 shrink-0 rounded-xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] flex justify-center items-center">
                            <FiCalendar size={20} />
                        </div>
                        <div className="min-w-0">
                            <div className="text-2xl font-semibold text-[rgb(26,26,24)] truncate">
                                {event?.name ?? "Ładowanie..."}
                            </div>
                            <div className="text-xs text-[rgb(107,104,99)] truncate">{event?.eventId}</div>
                        </div>
                    </div>
                    <div>
                        <input value={password} onChange={(e)=>setPassword(e.target.value)} className="border-2" type="text" />
                        <button onClick={buttonHandler} className="text-emerald-700"> Ustaw</button>
                    </div>

                    <div className="mb-6 bg-white/60 border border-[rgb(232,228,218)] rounded-3xl p-6 sm:p-8">
                        <div className="flex items-start justify-between gap-4 mb-5">
                            <div>
                                <div className="text-sm text-[rgb(107,104,99)] mb-1">Zdjęcia</div>
                                <div className="text-2xl font-semibold text-[rgb(26,26,24)]">
                                    {medias.length} {medias.length === 1 ? "zdjęcie" : "zdjęć"}
                                </div>
                            </div>
                            <div className="text-right">
                                <div className="text-sm text-[rgb(107,104,99)] mb-1">Status</div>
                                {isStopped ? (
                                    <div className="text-sm font-medium text-[rgb(26,26,24)]">
                                        Zakończono dodawnie {formatDate((event as any).stoppedAt)}
                                    </div>
                                ) : (
                                    <div className="text-sm font-medium text-[rgb(217,119,87)]">
                                        Można dodawać pliki
                                    </div>
                                )}
                            </div>
                        </div>

                        {previewMedias.length > 0 ? (
                            <div className="grid grid-cols-3 gap-2 mb-5">
                                {previewMedias.map((m: any, i: number) => (
                                    <div
                                        key={m.mediaId ?? i}
                                        className="relative aspect-square rounded-xl overflow-hidden bg-[rgb(232,228,218)]"
                                    >
                                        <Image
                                            src={m.fileUrl}
                                            alt="event photo"
                                            fill
                                            sizes="(max-width: 640px) 33vw, 200px"
                                            className="object-cover"
                                        />
                                    </div>
                                ))}
                            </div>
                        ) : (
                            <div className="w-full h-32 flex flex-col gap-2 justify-center items-center rounded-xl bg-[rgb(250,249,246)] border border-dashed border-[rgb(232,228,218)] text-[rgb(107,104,99)] mb-5">
                                <FiImage size={22} className="opacity-40" />
                                <span className="text-xs">Brak zdjęć do wyświetlenia</span>
                            </div>
                        )}

                        <button
                            onClick={() => router.push(`${pathname}/photos`)}
                            className="w-full flex items-center justify-center gap-2 rounded-xl border border-[rgb(232,228,218)] py-3 text-sm font-medium text-[rgb(26,26,24)] hover:bg-[rgb(250,249,246)] transition-colors"
                        >
                            Pokaż więcej
                            <FiArrowRight size={16} />
                        </button>
                    </div>

                    {event?.qrUrl ? (
                        <div className="bg-white/60 border border-[rgb(232,228,218)] rounded-3xl p-8 flex flex-col sm:flex-row items-center justify-center gap-6">
                            <div className="flex flex-col items-center gap-4">
                                <div className="text-sm text-[rgb(107,104,99)]">
                                    Zeskanuj, aby dodać zdjęcia do imprezy
                                </div>
                                <div className="p-4 bg-white rounded-2xl border border-[rgb(232,228,218)]">
                                    <Image src={event.qrUrl} alt="photo" width={260} height={260} />
                                </div>
                                <button
                                onClick={() => router.push(`${pathname}/print`)}
                                className="flex items-center gap-2 rounded-xl bg-[rgb(26,26,24)] text-white px-5 py-3 text-sm font-medium hover:bg-[rgb(26,26,24)]/90 transition-colors"
                            >
                                <FiPrinter size={16} />
                                Wydrukuj
                            </button>
                            </div>
                            
                        </div>
                    ) : (
                        <div className="w-full h-64 flex flex-col gap-3 justify-center items-center rounded-3xl bg-white/60 border border-dashed border-[rgb(232,228,218)] text-[rgb(107,104,99)]">
                            <span className="text-sm">Wczytywanie kodu QR...</span>
                        </div>
                    )}
                </div>
                
            
        </div>
    </div>)
    
}