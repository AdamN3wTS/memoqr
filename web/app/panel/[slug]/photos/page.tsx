"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { findFullEvent } from "@/lib/event";
import {  FullEventDto } from "@/types/event";
import { MediaDto } from "@/types/media";
import { redirect, useParams, usePathname } from "next/navigation";
import { useEffect, useState } from "react";
import Image from "next/image";
import { Geist } from "next/font/google";
import { FiDownload, FiEyeOff, FiImage, FiShare } from "react-icons/fi";
import { useRouter } from "next/navigation";

import {  BiDotsVertical } from "react-icons/bi";

const geistSans = Geist({
    subsets: ["latin"],
    variable: "--font-sans",
});

export default function Page(){
    const {slug:eventId} = useParams();
    const {token,user,isLoggedIn,loading,getValidToken} = UseAuthContext(); 
    const [event,setEvent] = useState<FullEventDto|null>(null);
    const [openMenuId, setOpenMenuId] = useState<string | null>(null);
    const router = useRouter();
    const pathname = usePathname();
    useEffect(() => {
    if (!openMenuId) return;

    const handleClickOutside = () => setOpenMenuId(null);

    document.addEventListener("click", handleClickOutside);
    return () => document.removeEventListener("click", handleClickOutside);
}, [openMenuId]);
    const fetchEvent = async () =>{
            const token = await getValidToken();
            if(token==null){
                return;
            }
            const res = await findFullEvent(eventId as string,token as string);
            const eventRes :FullEventDto = res.data as FullEventDto;
            console.log(eventRes);
            setEvent(eventRes); 
            if(res?.data==null){
                console.log(res.data);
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
    const toggleDots = (e: React.MouseEvent, mediaId: string) => {
    e.stopPropagation(); 
    setOpenMenuId(prev => prev === mediaId ? null : mediaId);
};
    return(<div className={`flex h-screen bg-[rgb(250,249,246)] ${geistSans.className}`}> 
        <NavPanel section="photos" state={1} events={[]} selectedEvent={eventId as string}/> 
    
    
        <div className="flex-1 overflow-y-auto">
            
                <div className="max-w-6xl mx-auto p-6 sm:p-10">

                <div className="mt-12 sm:mt-0 mb-8">
                    <div className="flex flex-col sm:flex-row sm:justify-between sm:items-center gap-4">
                        <div className="text-2xl font-semibold text-[rgb(26,26,24)]">Zdjęcia</div>
                        <div className="flex gap-3">
                            <button className="flex-1 sm:flex-none flex items-center justify-center gap-2 rounded-xl bg-[rgb(26,26,24)] text-white px-4 sm:px-5 py-2.5 sm:py-3 text-sm font-medium hover:bg-[rgb(26,26,24)]/90 transition-colors">
                                <FiDownload size={16} />
                                <span className="hidden xs:inline">Pobierz</span>
                            </button>
                            <button
                                onClick={() => router.push(`/panel/${eventId}/share`)}
                                className="flex-1 sm:flex-none flex items-center justify-center gap-2 rounded-xl bg-[rgb(26,26,24)] text-white px-4 sm:px-5 py-2.5 sm:py-3 text-sm font-medium hover:bg-[rgb(26,26,24)]/90 transition-colors"
                            >
                                <FiShare size={16} />
                                <span className="hidden xs:inline">Udostępnij</span>
                            </button>
                        </div>
                    </div>
                    <div className="text-sm text-[rgb(107,104,99)] mt-2">
                        {event?.medias?.length
                            ? `${event.medias.length} ${event.medias.length === 1 ? "zdjęcie" : "zdjęć"} dodanych do imprezy`
                            : "Tutaj pojawią się zdjęcia i wideo dodane przez gości"}
                    </div>
                </div>

                    {!event ? (
                        <div className="w-full h-64 flex flex-col gap-3 justify-center items-center rounded-3xl bg-white/60 border border-[rgb(232,228,218)] text-[rgb(107,104,99)]">
                            <FiImage size={28} className="opacity-50" />
                            <span className="text-sm">Wczytywanie zdjęć...</span>
                        </div>
                    ) : event.medias?.length ? (
                        <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-4 gap-4">
                            {event.medias.map((p: MediaDto) => (
                                p.fileUrl ? (
                                <div 
                                    key={p.mediaId} 
                                    className={`relative aspect-square group ${openMenuId === p.mediaId ? "z-30" : "z-0"}`}
                                >
                                    <div className="absolute inset-0 rounded-2xl overflow-hidden border border-[rgb(232,228,218)] bg-[rgb(244,241,234)]">
                                        <Image 
                                            src={p.fileUrl} 
                                            alt="photo" 
                                            fill
                                            sizes="(max-width: 640px) 50vw, (max-width: 1024px) 33vw, 25vw"
                                            className="object-cover group-hover:scale-105 transition-transform duration-300"
                                        />
                                    </div>

                                    <div className="absolute right-2 top-2">
                                        <button
                                            onClick={(e) => toggleDots(e, p.mediaId)}
                                            className="p-1.5 rounded-full bg-black/30 hover:bg-black/50 transition-colors"
                                        >
                                            <BiDotsVertical size={20} className="text-white" />
                                        </button>

                                        {openMenuId === p.mediaId && (
                                            <div 
                                                className="absolute right-0 top-full mt-1 w-40 bg-white rounded-xl shadow-lg border border-[rgb(232,228,218)] py-1 z-50"
                                                onClick={(e) => e.stopPropagation()}
                                            >
                                                <button className="w-full text-left px-4 py-2 text-sm hover:bg-[rgb(244,241,234)] flex items-center gap-2">
                                                    <FiDownload size={14} /> Pobierz
                                                </button>
                                                <button className="w-full text-left px-4 py-2 text-sm hover:bg-[rgb(244,241,234)] flex items-center gap-2">
                                                    <FiEyeOff size={14} /> Ustaw jako niewidoczne
                                                </button>
                                                <button className="w-full text-left px-4 py-2 text-sm text-red-600 hover:bg-red-50 flex items-center gap-2">
                                                    Usuń
                                                </button>
                                            </div>
                                        )}
                                    </div>
                                </div>
                            ) : null
                            ))}
                        </div>
                    ) : (
                        <div className="w-full h-64 flex flex-col gap-3 justify-center items-center rounded-3xl bg-white/60 border border-dashed border-[rgb(232,228,218)] text-[rgb(107,104,99)]">
                            <FiImage size={28} className="opacity-50" />
                            <span className="text-sm">Brak zdjęć — wyślij kod QR gościom, aby zaczęli dodawać</span>
                        </div>
                    )}
                </div>
            
        </div>
    </div>)
    
}