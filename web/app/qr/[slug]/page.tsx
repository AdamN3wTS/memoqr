"use client"
import { UseAuthContext } from "@/context/AuthContext";
import { findEvent } from "@/lib/event";
import { uploadDone, uploadMedia, uploadURL } from "@/lib/media";
import { create, getUserAgent } from "@/lib/userAgent";
import { EventDto } from "@/types/event";
import { UserAgentDto } from "@/types/userAgent";
import { redirect, useParams } from "next/navigation";
import { useEffect, useState } from "react";
import { Geist } from "next/font/google";
import { FiUploadCloud, FiCheckCircle, FiImage ,FiXCircle} from "react-icons/fi";
import { FcGallery } from "react-icons/fc";
import { LuGalleryVertical } from "react-icons/lu";
import { GrGallery } from "react-icons/gr";
import Link from "next/link";

const geistSans = Geist({
    subsets: ["latin"],
    variable: "--font-sans",
});

const MESSAGES = [
    "Trwa dodawanie...",
    "Bądź cierpliwy, wysyłamy pliki...",
    "Jeszcze chwila!",
    "Prawie gotowe...",
    "Przetwarzamy ostatnie zdjęcia..."
];

export default function Page() {
    const { slug: id } = useParams();
    const { user, isLoggedIn } = UseAuthContext();
    const [event, setEvent] = useState<EventDto | null>(null);
    const [files, setFiles] = useState<File[]>([]);
    const [userAgent, setUserAgent] = useState<UserAgentDto | null>(null);
    const [number, setNumber] = useState(0); 
    const [click, setClick] = useState(false);
    const [uploaded, setUploaded] = useState(false);
    const [messageIndex, setMessageIndex] = useState(0);
    const [isEndAt,setIsEndAt] = useState(false);
    const [endAtMessage,setEndAtMessage] = useState("");

    


    const finder = async () => {
        const res = await findEvent(id as string);
        if (res.success === false) return;
        setEvent(res.data as EventDto);
    };

    const userAgentHandler = async () => {
        let userAgentToken = localStorage.getItem("user-agent-token");
        console.log(userAgentToken);
        if (userAgentToken === null) {
            const newUserAgent = await create();
            if (newUserAgent.success === false) return;
            userAgentToken = newUserAgent.data;
            localStorage.setItem("user-agent-token", newUserAgent.data);
        }
        
        let UserAgent = await getUserAgent(userAgentToken!, id as string);
        
        if (UserAgent.success === false) {
            const newUserAgent = await create();
            if (newUserAgent.success === false) return;
            userAgentToken = newUserAgent.data;
            localStorage.setItem("user-agent-token", newUserAgent.data);
            UserAgent = await getUserAgent(userAgentToken!, id as string);
        }
        setUserAgent(UserAgent.data as UserAgentDto);
    };

    const addFiles = async (filesToUpload: File[]) => {
        if (!filesToUpload || filesToUpload.length === 0) return;

        setClick(true);
        setNumber(0);

        const url = `https://pub-f3305ea1ccfd4a74acd856c2877eade8.r2.dev/events/${id}/`;

        const getAddedBy = () => {
            return isLoggedIn ? user?.userId : userAgent?.visitorId;
        };

        let uploadedCount = 0;

        for (let i = 0; i < filesToUpload.length; i++) {
            const type = filesToUpload[i].type;
            const fileLength = filesToUpload[i].size;
            const ext = type.split('/')[1];

            const uploadRes = await uploadMedia(id as string, fileLength, type);
            if(uploadRes.success==false){
                setIsEndAt(true);
                setEndAtMessage(uploadRes.message);
                break;
            }
            const finalUrl = `${url}${uploadRes.data.mediaId}.${ext}`;
            
            await uploadURL(filesToUpload[i], uploadRes.data.uploadUrl, type, fileLength);
            const res = await uploadDone(finalUrl, getAddedBy() as string);
            
            if (res) {
                uploadedCount++;
                setNumber(uploadedCount);
            }
        }
        setUploaded(true);
    };

    useEffect(() => {
        finder();
        userAgentHandler();
    }, []);

    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files.length > 0) {
            const selectedFiles = Array.from(e.target.files);
            setFiles(selectedFiles);
            addFiles(selectedFiles);
        }
    };
    const addAgainHandler = ()=>{
        setClick(false);
        setFiles([]);
        setUploaded(false);
    }
    useEffect(() => {
        if (!click || uploaded) return;

        const interval = setInterval(() => {
            setMessageIndex((prevIndex) => (prevIndex + 1) % MESSAGES.length);
        }, 3000); 

        return () => clearInterval(interval);
    }, [click, uploaded]);

    const percentage = files.length > 0 ? (number / files.length) * 100 : 0;

    return (
        <div className={`w-full min-h-screen bg-[rgb(244,241,234)] flex justify-center items-center p-4 ${geistSans.className}`}>
            <div className="w-full max-w-md bg-white/60 border border-[rgb(232,228,218)] rounded-3xl shadow-sm p-8 flex flex-col items-center">

                <div className="mb-6 text-center">
                    <div className="font-semibold text-lg text-[rgb(26,26,24)]">
                        {event?.name ?? "MemoQR"}
                    </div>
                    <div className="text-sm text-[rgb(107,104,99)] mt-1">
                        Dodaj swoje zdjęcia i wideo z imprezy
                    </div>
                </div>

                {!click ? (
                    <div className="w-full h-60 flex flex-col gap-4">
                        <label className="w-full h-40 flex flex-col gap-2 justify-center items-center rounded-2xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] font-medium border border-dashed border-[rgb(217,119,87)]/30 cursor-pointer hover:bg-[rgb(217,119,87)]/20 transition-all">
                        <FiUploadCloud size={28} />
                        <span className="text-base">Dodaj Pliki</span>
                        <span className="text-xs text-[rgb(217,119,87)]/70 font-normal">kliknij, aby wybrać zdjęcia</span>
                        <input 
                            type="file" 
                            multiple 
                            onChange={handleFileChange} 
                            className="hidden" 
                        />
                    </label>
                        <Link href={`/event/${id}`}>
                        <button 
                            
                            className="w-full h-14 flex justify-center items-center gap-2 rounded-2xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] font-medium border border-[rgb(217,119,87)]/20 cursor-pointer hover:bg-[rgb(217,119,87)]/20 transition-colors"
                        >
                            <GrGallery size={18} />
                            Przeglądaj zdjęcia 
                        </button>
                        </Link>
                    </div>
                    
                    
                ) : !uploaded ? (
                    <div className="w-full flex flex-col justify-center items-center">
                        <div className="text-sm font-medium text-[rgb(184,85,47)] text-center animate-pulse">
                            {MESSAGES[messageIndex]}
                        </div>
                        <div className="w-full h-3 border border-[rgb(232,228,218)] overflow-hidden rounded-full mt-4 bg-[rgb(244,241,234)]">
                            <div 
                                className="h-full bg-[rgb(217,119,87)] transition-all duration-300 ease-out" 
                                style={{ width: `${percentage}%` }}
                            />
                        </div>
                        <div className="text-xs text-[rgb(107,104,99)] mt-2">
                            {number} / {files.length} plików
                        </div>
                    </div>
                ) : isEndAt==false ? (
                    <div className="w-full flex flex-col justify-center items-center gap-6">
                        <div className="flex flex-col items-center gap-2 text-emerald-700 text-center">
                            <FiCheckCircle size={32} />
                            <span className="font-medium">Pliki dodane. Udanej zabawy!</span>
                        </div>
                        <button 
                            onClick={addAgainHandler} 
                            className="w-full h-14 flex justify-center items-center gap-2 rounded-2xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] font-medium border border-[rgb(217,119,87)]/20 cursor-pointer hover:bg-[rgb(217,119,87)]/20 transition-colors"
                        >
                            <FiImage size={18} />
                            Dodaj więcej plików
                        </button>
                        <button 
                            onClick={addAgainHandler} 
                            className="w-full h-14 flex justify-center items-center gap-2 rounded-2xl bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] font-medium border border-[rgb(217,119,87)]/20 cursor-pointer hover:bg-[rgb(217,119,87)]/20 transition-colors"
                        >
                            <GrGallery size={18} />
                            Przeglądaj zdjęcia 
                        </button>
                    </div>
                ):<div className="w-full flex flex-col justify-center items-center gap-6">
                        <div className="flex flex-col items-center gap-2 text-red-700 text-center">
                            <FiXCircle size={32} />
                            <span className="font-medium">{endAtMessage} Udanej zabawy!</span>
                        </div>
                        
                    </div>}
            </div>
        </div>
    );
}