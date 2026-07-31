"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { findFullEvent, getMyEvent } from "@/lib/event";
import { EventDto, FullEventDto } from "@/types/event";
import { MediaDto } from "@/types/media";
import { redirect, useParams } from "next/navigation";
import { useEffect, useState } from "react";
import Image from "next/image";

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
    redirect("/panel")
    return(<div className="flex h-screen "> 
    <div className="hidden sm:block">
        <NavPanel section="photos" state={1} events={[]} selectedEvent={eventId as string}/> 
    </div>
    
    
        <div className="flex-1 text-black p-3">
            
                <div className="flex-1 text-black p-3">
                    <div>elo tutaj bedziesz mial statystki albo to wyjebe</div>
                    
                </div>
            
            
        </div>
    </div>)
    
}

