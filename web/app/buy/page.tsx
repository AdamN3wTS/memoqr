"use client"

import { UseAuthContext } from "@/context/AuthContext";
import getPackages from "@/lib/package";
import { PackageDto } from "@/types/package"
import Link from "next/link";
import { redirect } from "next/navigation";
import { useEffect, useState } from "react"


export default function Buy(){
    const {isLoggedIn,loading} = UseAuthContext();
    const [packages,setPackages] = useState<PackageDto[]|null>(null);
    const fetcher = async ()=>{
        const res = await getPackages();
        if(res.success==false){
            return;
        }
        const data:PackageDto[]=res.data as PackageDto[];
        setPackages(data);
        return;
    }
    useEffect(()=>{
        if (loading) return; 
        if(!isLoggedIn){
            redirect("/");
        }
        fetcher();
    },[isLoggedIn,loading])
    return(
        <div className="w-screen min-h-screen flex items-center justify-center px-4 sm:py-8">
            <div className="bg-[rgb(244,241,234)] w-full max-w-6xl rounded-4xl overflow-hidden px-8 py-10">
                
                    <div className="w-full h-full grid grid-cols-3 gap-4 ">
                        {packages?.slice() 
    .sort((a, b) => a.price - b.price).map((p:PackageDto)=>(
                            <div key={p.packageId} className="border border-neutral-200 shadow-md rounded-4xl h-128 py-4 px-3">
                            <div className="flex flex-col justify-between items-center w-full h-full">
                                    <div className=""> </div>
                                    <div className="flex flex-col gap-4"> 
                                        <div> {p.name}</div>
                                        <div> {p.limit}</div>
                                        
                                    </div>
                                    
                                    <Link href={`/buy/${p.packageId}`}><div> Buy</div></Link>

                            </div>
                        </div>
                        ))}
                        
                        
                </div>
                    
            </div>
        </div>
    )
}