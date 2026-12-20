import { AppState } from "./appstate";
import { ChatGraphApiService } from "./ChatMigration/Common/chat-graphapiservice";
import { SQLDBManager } from "./database-manager";
import { GraphApi } from "./graph-api";
import { LibResponse } from "./models/model";
export declare class ActionExecutorService {
    private migrationGraphApi;
    private privateChatGraphApi;
    private appState;
    SQLDBManager: SQLDBManager;
    constructor(migrationGraphApi: GraphApi, privateChatGraphApi: ChatGraphApiService, appState: AppState);
    ExecuteAction(ReRunFetchTime?: any): Promise<LibResponse>;
}
