import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
export declare class MigrateMemberShipService {
    private graphApi;
    private PrivateChatGraphApi;
    appState: AppState;
    action: string;
    constructor(graphApi: GraphApi, PrivateChatGraphApi: ChatGraphApiService, appState: AppState);
    AddMembershipForChat(): Promise<void>;
    MigrateMembership(): Promise<void>;
}
