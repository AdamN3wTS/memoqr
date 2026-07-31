import { MediaDto } from "./media";

export interface UserAgentDto{
    name:string|null,
    visitorToken:string,
    visitorId:string,
    medias:MediaDto[]|[]
}