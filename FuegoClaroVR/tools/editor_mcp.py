import sys, json, urllib.request
url='http://127.0.0.1:8080/mcp'
headers={'Content-Type':'application/json','Accept':'application/json, text/event-stream'}
def rpc(method, params, id=1):
    body={'jsonrpc':'2.0','method':method,'params':params}
    if id: body['id']=id
    req=urllib.request.Request(url,json.dumps(body).encode(),headers)
    with urllib.request.urlopen(req,timeout=50) as r:
        if r.headers.get('Mcp-Session-Id'): headers['Mcp-Session-Id']=r.headers['Mcp-Session-Id']
        s=r.read().decode()
        if not s.strip(): return {}
        return json.loads(next((l[6:] for l in reversed(s.splitlines()) if l.startswith('data: ') and 'id' in json.loads(l[6:])),s))
rpc('initialize',{'protocolVersion':'2025-03-26','capabilities':{},'clientInfo':{'name':'FuegoClaroVR','version':'1'}})
rpc('notifications/initialized',{},None)
if sys.argv[1]=='schema':
    print(next(t['inputSchema'] for t in rpc('tools/list',{})['result']['tools'] if t['name']==sys.argv[2]))
elif sys.argv[1]=='read':
    for uri in sys.argv[2:]: print(str(rpc('resources/read',{'uri':'mcpforunity://'+uri}))[:4000])
else:
    args=json.loads(sys.argv[2]) if len(sys.argv)>2 else {}
    print(json.dumps(rpc('tools/call',{'name':sys.argv[1],'arguments':args}),ensure_ascii=True)[:4000])


