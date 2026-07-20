"use client";
import { UseAuthContext } from "@/context/AuthContext";
import { newEvent } from "@/lib/event";
import { redirect, useParams } from "next/navigation";
import { useEffect, useState } from "react";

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
    return(<div className="w-full h-full flex flex-col items-center justify-center">
        {planId}
        
                <input placeholder="Name" value={name} onChange={(e)=>setName(e.target.value)} ></input>
                <input 
                type="number" 
                placeholder="Quantity" 
                value={type} 
                onChange={(e) => setType(Number(e.target.value))} 
                />
                <button onClick={()=>buttonHandler()}>Wykup</button>
        </div>);
}