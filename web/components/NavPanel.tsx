"use client"
import { UseAuthContext } from '@/context/AuthContext';
import { logout } from '@/lib/auth';
import { EventDto } from '@/types/event';
import { Geist } from 'next/font/google';
import Link from 'next/link';
import { redirect, usePathname } from 'next/navigation';
import { useRouter } from 'next/navigation';
import { useState } from 'react';
import { FiSettings, FiMenu, FiX } from 'react-icons/fi';
const geistSans = Geist({
  subsets: ['latin'],
  variable: '--font-sans', 
});
export default function NavPanel({state,events,selectedEvent,section}:{state:number,events:EventDto[]|null,selectedEvent:string|null,section:string}){
    const {isLoggedIn,loading,getValidToken,logout} = UseAuthContext();
    const pathname = usePathname()
    const router = useRouter();
    const [isOpen, setIsOpen] = useState(false);
    const logoutHandler = async () =>{
        await logout();
    }
    const clickEvent = ()=>{
        router.push(`/panel`)
        setIsOpen(false);
    }
    if(!pathname.includes("panel")){
        return null;
    }

    const navContent = (
    <>
    <div className="px-6 py-8 border-b border-[rgb(232,228,218)] flex items-center justify-between">
        <div className="flex items-center gap-2 text-[rgb(26,26,24)] font-medium">
        </div>
        <button 
            onClick={()=>setIsOpen(false)} 
            className="sm:hidden w-9 h-9 flex justify-center items-center rounded-full text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)]"
        >
            <FiX size={20}/>
        </button>
    </div>
    {state==0
    
    ?
    <div className="flex flex-col gap-1 px-4 py-4">
        <div className='flex justify-center items-center'>
            <div  className="px-3 py-2.5 rounded-2xl text-[rgb(184,85,47)] 
                font-medium text-sm">
                Wybierz imprezę 
        </div>
        
    </div>
       
    {events?.map((e:EventDto)=>(<div key={e.eventId} className="px-3 py-2.5 rounded-2xl text-[rgb(107,104,99)] 
            hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] 
            transition-all font-medium text-sm"> {e.name} </div>))}
        
    </div>
    :
    <div className="flex flex-col gap-1 px-4 py-4">
        {
            events?.length==1
            ?
            null
            :
            <div  onClick={clickEvent} className="px-3 py-2.5 rounded-2xl text-[rgb(107,104,99)] 
            hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] 
            transition-all font-medium text-sm cursor-pointer">
            Cofnij do wyboru imprezy
            </div>

        }
        <Link href={`/panel/${selectedEvent}`} onClick={()=>setIsOpen(false)} className={`px-3 py-2.5 rounded-2xl ${section=="main" ?"bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)]  font-medium text-sm border border-[rgb(217,119,87)]/20" 
            : "text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] transition-all font-medium text-sm"
        }`}>
            Strona Główna
        </Link>
        <Link href={`/panel/${selectedEvent}/photos`} onClick={()=>setIsOpen(false)} className={`px-3 py-2.5 rounded-2xl ${section=="photos" ?"bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)]  font-medium text-sm border border-[rgb(217,119,87)]/20" 
            : "text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] transition-all font-medium text-sm"
        }`}>
            Zdjęcia
        </Link>

        <Link href={`/panel/${selectedEvent}/share`} onClick={()=>setIsOpen(false)} className={`px-3 py-2.5 rounded-2xl
        ${section=="share" ?"bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)]  font-medium text-sm border border-[rgb(217,119,87)]/20" 
            : "text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] transition-all font-medium text-sm"
        }
            `}
            >
            Udostępnianie
        </Link>
    </div>
    }
    

    <div className="absolute bottom-0 w-full px-4 py-6 border-t border-[rgb(232,228,218)]">
        
        <div className='w-full flex items-center'>
            
            <button onClick={logoutHandler} className="px-3 py-2.5 rounded-2xl text-[rgb(107,104,99)] 
            hover:bg-[rgb(250,249,246)] hover:text-[rgb(184,85,47)] 
            transition-all font-medium text-sm w-full text-left">
            Wyloguj
        </button>
        <div className='w-14 h-9 rounded-full flex justify-center items-center bg-[rgb(20,20,19)] text-white cursor-pointer hover:bg-[rgb(61,61,58)]'>
                <FiSettings size={22}/>

            </div>
        </div>
        
    </div>
    </>
    );

    return(<>
    <button 
        onClick={()=>setIsOpen(true)}
        className="md:hidden fixed top-4 left-4 z-50 w-11 h-11 flex justify-center items-center rounded-2xl bg-[rgb(244,241,234)] border border-[rgb(232,228,218)] text-[rgb(26,26,24)] shadow-sm"
    >
        <FiMenu size={20}/>
    </button>

    {isOpen && (
        <div 
            onClick={()=>setIsOpen(false)}
            className="md:hidden fixed inset-0 bg-black/30 z-40"
        />
    )}

    <nav className={`shrink-0 fixed md:sticky top-0 h-screen bg-[rgb(244,241,234)] left-0 z-50 
    border-r border-[rgb(232,228,218)] w-80
    transition-transform duration-300 ease-in-out
    ${isOpen ? "translate-x-0" : "-translate-x-full"} md:translate-x-0`}>
        {navContent}
    </nav>
    </>)
}