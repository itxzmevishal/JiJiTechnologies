import { SQLDBManager } from "../..";
import { AppState } from "../../appstate";
import { GraphApi } from "../../graph-api";
import { ChatGraphApiService } from "../Common/chat-graphapiservice";
export declare class ChatActionService {
    private graphAPI;
    private privateChatGraphAPI;
    private appState;
    sQLDBManager: SQLDBManager;
    constructor(graphAPI: GraphApi, privateChatGraphAPI: ChatGraphApiService, appState: AppState);
    ChatActionExecutor(taskId: any, ReRunFetchTime?: any): Promise<void>;
}
