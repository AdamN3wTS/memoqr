"use client"
import { UseAuthContext } from "@/context/AuthContext";
import { findEvent } from "@/lib/event";
import { uploadDone, uploadMedia, uploadURL } from "@/lib/media";
import { EventDto } from "@/types/event";
import { useParams } from "next/navigation"
import { useEffect, useState } from "react";

export default function Page(){
    const {slug:id} = useParams();
    const {user}= UseAuthContext();
    const [event,setEvent] = useState<EventDto|null>(null)
    const [files,setFiles] = useState<File[]>([]);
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
    const addFiles = async () =>{
        const url=`https://pub-f3305ea1ccfd4a74acd856c2877eade8.r2.dev/events/${id}/`;
        for(let i =0;i<files?.length!;i++){
            const type = files![i].type;
            const fileLength = files![i].size;
            const ext = type.split('/')[1]
            const uploadRes = await uploadMedia(id as string,fileLength,type);
            console.log(uploadRes);
            const finalUrl = url+uploadRes.mediaId+`.${ext}`;
            const uploadPut = await uploadURL(files[i],uploadRes.uploadUrl,type,fileLength);
            console.log(user);
            const uplaodDone = await uploadDone(finalUrl,user?.userId as string);
            
        }
    }
    useEffect(()=>{
        finder();
    },[])
    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files) {
            setFiles(Array.from(e.target.files)); 
        }
    }
    return(<div> Zaraz dodasz zdjęcia ziomeczku
        <div>
            <input  className="w-20 h-20 bg-amber-500" type="file" multiple onChange={handleFileChange}/>
            <button onClick={addFiles} disabled={files!.length === 0}>
                Wyślij
            </button>
        </div>
    </div>)
}