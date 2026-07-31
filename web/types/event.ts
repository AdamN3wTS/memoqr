import { MediaDto } from "./media"

export interface EventDto{
    eventId:string,
    name:string,
    packageId:string,
    type:number,
    status:number,
    endAt:Date,
    stoppedAt:Date|null,
    qrUrl:string,

}
export interface FullEventDto{
    eventId:string,
    name:string,
    packageId:string,
    type:number,
    status:number,
    endAt:Date,
    stoppedAt:Date|null
    medias:MediaDto[]|[],
    qrUrl:string,
    isPassowrd:string
    limit:number,
    mediasLength:number
}