"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { getMyEvent } from "@/lib/event";
import { EventDto } from "@/types/event";
import { redirect } from "next/navigation";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";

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
    
    return(<div className="flex h-screen "> 
    <div className="hidden sm:block">
        <NavPanel  section="state" state={0} events={events} selectedEvent={null}/> 
    </div>
    
    
        <div className="flex-1 text-black p-3">
           
                <div className="flex flex-col">
                    <div className="flex justify-center">MemoQR</div>

                    <div className="flex justify-center pt-10"> Wybierz imprezę </div>

                    <div className="flex flex-col pt-8 gap-3">
                        {events?.map((e:EventDto)=>(<div key={e.eventId} onClick={()=>clickEvent(e.eventId)} className="bg-amber-200 p-4 flex flex-col gap2">

                            <div>{e.name}</div>
                            <div>{e.eventId}</div>

                        </div>))}
                    </div>
                </div>
                
            
        </div>
    </div>)
    
}

