"use client"
import { UseAuthContext } from '@/context/AuthContext';
import { EventDto } from '@/types/event';
import { Geist } from 'next/font/google';
import Link from 'next/link';
import { redirect, usePathname } from 'next/navigation';
import { useRouter } from 'next/navigation';
import { FiSettings } from 'react-icons/fi';
const geistSans = Geist({
  subsets: ['latin'],
  variable: '--font-sans', 
});
export default function NavPanel({state,events,selectedEvent,section}:{state:number,events:EventDto[]|null,selectedEvent:string|null,section:string}){
    const {isLoggedIn,loading} = UseAuthContext();
    const pathname = usePathname()
    const router = useRouter();

    const clickEvent = ()=>{
        router.push(`/panel`)
    }
    if(!pathname.includes("panel")){
        return null;
    }
    return(<nav className=" shrink-0 sticky top-0 w-80 h-screen bg-[rgb(244,241,234)] left-0 z-50 
    border-r border-[rgb(232,228,218)]">

    <div className="px-6 py-8 border-b border-[rgb(232,228,218)]">
        <div className="flex items-center gap-2 text-[rgb(26,26,24)] font-medium">
        </div>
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
            transition-all font-medium text-sm">
            Cofnij do wyboru imprezy
            </div>

        }
        <Link href={`/panel/${selectedEvent}`} className={`px-3 py-2.5 rounded-2xl ${section=="main" ?"bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)]  font-medium text-sm border border-[rgb(217,119,87)]/20" 
            : "text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] transition-all font-medium text-sm"
        }`}>
            Strona Główna
        </Link>
        <Link href={`/panel/${selectedEvent}/photos`} className={`px-3 py-2.5 rounded-2xl ${section=="photos" ?"bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)]  font-medium text-sm border border-[rgb(217,119,87)]/20" 
            : "text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] transition-all font-medium text-sm"
        }`}>
            Zdjęcia
        </Link>

        <Link href="" className={`px-3 py-2.5 rounded-2xl
        ${section=="stats" ?"bg-[rgb(217,119,87)]/10 text-[rgb(217,119,87)]  font-medium text-sm border border-[rgb(217,119,87)]/20" 
            : "text-[rgb(107,104,99)] hover:bg-[rgb(250,249,246)] hover:text-[rgb(26,26,24)] transition-all font-medium text-sm"
        }
            `}
            >
            Statystyki
        </Link>
    </div>
    }
    

    <div className="absolute bottom-0 w-full px-4 py-6 border-t border-[rgb(232,228,218)]">
        
        <div className='w-full flex items-center'>
            
            <button className="px-3 py-2.5 rounded-2xl text-[rgb(107,104,99)] 
            hover:bg-[rgb(250,249,246)] hover:text-[rgb(184,85,47)] 
            transition-all font-medium text-sm w-full text-left">
            Wyloguj
        </button>
        <div className='w-14 h-9 rounded-full flex justify-center items-center bg-[rgb(20,20,19)] text-white cursor-pointer hover:bg-[rgb(61,61,58)]'>
                <FiSettings size={22}/>

            </div>
        </div>
        
    </div>
</nav>)
}