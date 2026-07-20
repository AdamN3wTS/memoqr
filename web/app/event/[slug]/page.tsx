"use client"
import { UseAuthContext } from "@/context/AuthContext";
import { findEvent } from "@/lib/event";
import { uploadDone, uploadMedia, uploadURL } from "@/lib/media";
import { EventDto } from "@/types/event";
import { useParams } from "next/navigation"
import { useEffect, useState } from "react";

export default function Page(){
    const {slug:id} = useParams();
    const [event,setEvent] = useState<EventDto|null>(null)
    const finder = async () =>{
        const res = await findEvent(id as string);
        if(res.success==false){
            console.log(res);
            return;
        }
        const event:EventDto = res.data as EventDto;
        setEvent(event);
        return;
    }
    
    useEffect(()=>{
        finder();
    },[])
    
    return(<div> 
        <div>
            tutaj będą widoczne zdjęcia :) dla inntych
        </div>
    </div>)
}