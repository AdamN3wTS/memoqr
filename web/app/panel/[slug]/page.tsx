"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { findFullEvent, getMyEvent } from "@/lib/event";
import { EventDto, FullEventDto } from "@/types/event";
import { redirect, useParams } from "next/navigation";
import { useEffect, useState } from "react";

export default function Page(){
    const {slug:eventId} = useParams();
    const {token,user,isLoggedIn,loading,getValidToken} = UseAuthContext(); 
    const [event,setEvent] = useState<FullEventDto|null>(null);
    
    const fetchEvent = async () =>{
        const token = await getValidToken();
        if(token==null){
            return;
        }
        const res = await findFullEvent(eventId as string,token as string);
        const eventRes :FullEventDto = res.data as FullEventDto;
        setEvent(eventRes); 
    }
    useEffect(() => {
        if(!eventId){
            return;
        }
        if(!token||!isLoggedIn){
            return;
        }
       
        if(user?.events.length==0){
        console.log(user);
        return redirect("/buy");
        }
        fetchEvent();
    }, [isLoggedIn,loading]);
    
    return(<div className="flex h-screen "> 
    <div className="hidden sm:block">
        <NavPanel section="main" state={1} events={[]} selectedEvent={eventId as string}/> 
    </div>
    
    
        <div className="flex-1 text-black p-3">
            
                <div>{event?.eventId} {event?.name}</div>

            
            
        </div>
    </div>)
    
}

