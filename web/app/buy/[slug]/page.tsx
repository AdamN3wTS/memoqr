"use client";
import { UseAuthContext } from "@/context/AuthContext";
import { newEvent } from "@/lib/event";
import { redirect, useParams } from "next/navigation";
import { useEffect, useState } from "react";
import { FiCalendar, FiTag } from "react-icons/fi";

export default function Page(){
    const {getValidToken,isLoggedIn,loading}=UseAuthContext();
    const { slug: planId } = useParams();
    const [name,setName]=useState("")
    const [type,setType]=useState<number>(10)
    const agreeType = [10,20,30]
    const buttonHandler =async ()=>{
        if(!agreeType.includes(type)){
                console.log('bad')
                return;
        }
        const token = await getValidToken();
        if(token==null){
                console.log('brak tokena');
                return;
        }
        const req = await newEvent(token,planId as string,name,type);
        if (req.success==false){
                console.log(req);
                return;
        }
        console.log('success')
        redirect("/panel");        
    }
    useEffect(()=>{
        if (loading) return; 
            if(!isLoggedIn){
                redirect("/");
            }
            
        },[isLoggedIn])
    return(
        <div className="w-screen min-h-screen flex items-center justify-center px-4 py-8">
            <div className="bg-[rgb(244,241,234)] w-full max-w-md rounded-4xl overflow-hidden px-8 py-10">

                <div className="flex flex-col gap-1 mb-6 text-center">
                    <h1 className="text-2xl font-semibold text-[rgb(26,26,24)]">Utwórz imprezę</h1>
                    <p className="text-sm text-[rgb(107,104,99)]">
                        Pakiet <span className="font-medium text-[rgb(217,119,87)]">{planId}</span>
                    </p>
                </div>

                <div className="flex flex-col gap-4">
                    <div className="flex flex-col gap-1.5">
                        <label className="text-sm font-medium text-[rgb(26,26,24)]" htmlFor="name">
                            Nazwa imprezy
                        </label>
                        <div className="relative">
                            <FiCalendar className="absolute left-3 top-1/2 -translate-y-1/2 text-[rgb(107,104,99)]" size={16} />
                            <input
                                id="name"
                                placeholder="np. Wesele Ani i Marka"
                                value={name}
                                onChange={(e)=>setName(e.target.value)}
                                className="outline-none pl-9 pr-3 py-2 rounded-2xl w-full
                                bg-[rgb(250,249,246)] border border-[rgb(232,228,218)]
                                text-[rgb(26,26,24)] placeholder:text-[rgb(107,104,99)]
                                focus:border-[rgb(217,119,87)] focus:ring-2 focus:ring-[rgb(217,119,87)]/20
                                transition-all"
                            />
                        </div>
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <label className="text-sm font-medium text-[rgb(26,26,24)]">
                            Wariant
                        </label>
                        <div className="flex gap-2">
                            {agreeType.map((t) => (
                                <button
                                    key={t}
                                    type="button"
                                    onClick={() => setType(t)}
                                    className={`flex-1 flex flex-col items-center gap-0.5 px-3 py-2.5 rounded-2xl border font-medium text-sm transition-all
                                    ${type === t
                                        ? "bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)] border-[rgb(217,119,87)]/40"
                                        : "bg-[rgb(250,249,246)] text-[rgb(107,104,99)] border-[rgb(232,228,218)] hover:bg-[rgb(232,228,218)]"
                                    }`}
                                >
                                    <FiTag size={14} />
                                    {t}
                                </button>
                            ))}
                        </div>
                    </div>

                    <button
                        onClick={()=>buttonHandler()}
                        className="mt-2 bg-[rgb(217,119,87)] px-4 py-2.5 rounded-2xl cursor-pointer
                        text-[rgb(244,241,234)] font-medium
                        hover:bg-[rgb(184,85,47)] transition-all
                        border-2 border-[rgb(232,228,218)]"
                    >
                        Wykup
                    </button>
                </div>
            </div>
        </div>
    );
}