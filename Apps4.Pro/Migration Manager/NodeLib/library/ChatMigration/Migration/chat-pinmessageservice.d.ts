import { ChatGraphApiService } from "../Common/chat-graphapiservice";
import { ChatCommonService } from "../Common/chat-commonservice";
export declare class ChatPinMessagesService {
    private PrivateChatGraphApi;
    chatCommonService: ChatCommonService;
    constructor(PrivateChatGraphApi: ChatGraphApiService);
    PinnedMsg(chatid: any): Promise<any>;
    PostPinnedMsg(chatid: any, messageid: any): Promise<any>;
    MigratePinnedMsg(ps: any, sourceChat: any, targetChat: any, actionMsg: any, action: any): Promise<void>;
}
