"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { getMyEvent } from "@/lib/event";
import { EventDto } from "@/types/event";
import { redirect } from "next/navigation";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { Geist } from "next/font/google";
import { FiCalendar, FiChevronRight, FiPlusCircle } from "react-icons/fi";

const geistSans = Geist({
    subsets: ["latin"],
    variable: "--font-sans",
});

export default function Page(){
    const {token,user,isLoggedIn,loading,refreshUser} = UseAuthContext(); 
    const [events,setEvents] = useState<EventDto[]>([]);
     
    const router = useRouter();


    const getEvents = async (token:string) => {
        const res = await getMyEvent(token);
        if(res.success==true){
            const resData:EventDto[] = res.data as EventDto[];
            setEvents(resData);
            if(resData?.length === 0){
                return redirect("/buy");
            }   
        }
    }
    const clickEvent = (eventId:string)=>{
        router.push(`/panel/${eventId}`)
    }
    useEffect(() => {
        if(loading){
            return;
        }
        if(!token||!isLoggedIn){
            redirect("/");
            return;
        }
        getEvents(token);
        
        
    }, [isLoggedIn,loading]);
    
    return(<div className={`flex h-screen bg-[rgb(250,249,246)] ${geistSans.className}`}> 
    
        <NavPanel  section="state" state={0} events={events} selectedEvent={null}/> 
    
    
        <div className="flex-1 overflow-y-auto">
           
                <div className="max-w-3xl mx-auto p-6 sm:p-10 pt-20 sm:pt-10">

                    <div className="mb-8">
                        <div className="font-semibold text-lg text-[rgb(217,119,87)]">MemoQR</div>
                        <div className="text-2xl font-semibold text-[rgb(26,26,24)] mt-1">Wybierz imprezę</div>
                        <div className="text-sm text-[rgb(107,104,99)] mt-1">
                            {events?.length
                                ? `${events.length} ${events.length === 1 ? "impreza dostępna" : "imprez dostępnych"}`
                                : "Twoje imprezy pojawią się tutaj"}
                        </div>
                    </div>

                    <div className="flex flex-col gap-3">
                        {events?.map((e:EventDto)=>(
                            <div 
                                key={e.eventId} 
                                onClick={()=>clickEvent(e.eventId)} 
                                className="bg-white/60 hover:bg-white border border-[rgb(232,228,218)] rounded-2xl p-5 flex items-center gap-4 cursor-pointer transition-all group"
                            >
                                <div className="w-11 h-11 shrink-0 rounded-xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] flex justify-center items-center">
                                    <FiCalendar size={20} />
                                </div>
                                <div className="flex-1 min-w-0">
                                    <div className="font-medium text-[rgb(26,26,24)] truncate">{e.name}</div>
                                    <div className="text-xs text-[rgb(107,104,99)] truncate">{e.eventId}</div>
                                </div>
                                <FiChevronRight className="text-[rgb(107,104,99)] group-hover:text-[rgb(217,119,87)] transition-colors shrink-0" size={18} />
                            </div>
                        ))}

                        {events?.length === 0 && (
                            <div className="w-full h-48 flex flex-col gap-3 justify-center items-center rounded-3xl bg-white/60 border border-dashed border-[rgb(232,228,218)] text-[rgb(107,104,99)]">
                                <FiPlusCircle size={28} className="opacity-50" />
                                <span className="text-sm">Nie masz jeszcze żadnej imprezy</span>
                            </div>
                        )}
                    </div>
                </div>
                
            
        </div>
    </div>)
    
}