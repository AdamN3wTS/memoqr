"use client"
import EventCard from "@/components/eventCard";
import NavPanel from "@/components/NavPanel";
import { UseAuthContext } from "@/context/AuthContext";
import { findFullEvent, getMyEvent } from "@/lib/event";
import { EventDto, FullEventDto } from "@/types/event";
import { MediaDto } from "@/types/media";
import { redirect, useParams, usePathname } from "next/navigation";
import { useEffect, useState } from "react";
import Image from "next/image";
import { Geist } from "next/font/google";
import { FiImage, FiShare } from "react-icons/fi";
import { useRouter } from "next/navigation";

const geistSans = Geist({
    subsets: ["latin"],
    variable: "--font-sans",
});

export default function Page(){
    const {slug:eventId} = useParams();
    const {token,user,isLoggedIn,loading,getValidToken} = UseAuthContext(); 
    const [event,setEvent] = useState<FullEventDto|null>(null);
    const router = useRouter();
    const pathname = usePathname();
    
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
    
    return(<div className={`flex h-screen bg-[rgb(250,249,246)] ${geistSans.className}`}> 
        <NavPanel section="share" state={1} events={[]} selectedEvent={eventId as string}/> 
    
    
        <div className="flex-1 overflow-y-auto">
            
                <div className="max-w-6xl mx-auto p-6 sm:p-10">

                    <div className="mt-12 sm:mt-0 mb-8">
                        <div className="text-2xl flex justify-between font-semibold text-[rgb(26,26,24)]">
                            <div>Udostępnianie</div>
                            
                        </div>
                        
                    </div>

                    
                </div>
            
        </div>
    </div>)
    
}