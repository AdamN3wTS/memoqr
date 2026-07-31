import { safeJson } from "./fetchHelper";

const url = process.env.NEXT_PUBLIC_API_URL;

export async function getMyEvent(token:string){
    if(!url) return null;
    const req = await fetch(`${url}/event/my`,{
        method:'GET',
        headers:{
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        
    })
    return safeJson(req);
}

export async function newEvent(token:string,packageId:string,name:string,type:number){
    if(!url) return null;
    const req = await fetch(`${url}/event/new-event`,{
        method:'POST',
        headers:{
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body:JSON.stringify({PackageId:packageId,Name:name,Type:type})
        
    })
    return safeJson(req);
}
export async function findEvent(eventId:string){
    if(!url) return null;
    const req = await fetch(`${url}/event/find/${eventId}`,{
        method:'GET',
        headers:{
            "Content-Type": "application/json",
        },
        
        
    })
    return safeJson(req);
}
export async function findFullEvent(eventId:string,token:string){
    if(!url) return null;
    const req = await fetch(`${url}/event/find-full-owner/${eventId}`,{
        method:'GET',
        headers:{
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        
        
    })
    return safeJson(req);
}
export async function findFullEventGuest(eventId:string){
    if(!url) return null;
    const req = await fetch(`${url}/event/find-full-guest/${eventId}`,{
        method:'GET',
        headers:{
            "Content-Type": "application/json",
            
        },
        
        
    })
    return safeJson(req);
}
export async function setPassword(eventId:string,password:string,token:string){
    if(!url) return null;
    const req = await fetch(`${url}/event/set-password`,{
        method:'POST',
        headers:{
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body:JSON.stringify({EventId:eventId,password:password})
        
    })
    return safeJson(req);
}

export async function checkPassword(eventId:string,password:string){
    if(!url) return null;
    const req = await fetch(`${url}/event/check-password`,{
        method:'POST',
        headers:{
            "Content-Type": "application/json",
        },
        body:JSON.stringify({EventId:eventId,password:password})
        
    })
    return safeJson(req);
}