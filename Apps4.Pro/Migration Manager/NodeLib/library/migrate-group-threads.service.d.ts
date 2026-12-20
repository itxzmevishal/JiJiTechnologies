import { AppState } from './appstate';
import { GraphApi } from './graph-api';
export declare class MigrateGroupThreads {
    private graphApi;
    private appState;
    threads: any[];
    constructor(graphApi: GraphApi, appState: AppState);
    getGroupThreads(groupId: any): Promise<any[]>;
    resolveThreads(groupId: any, threads: any): Promise<any[]>;
}
