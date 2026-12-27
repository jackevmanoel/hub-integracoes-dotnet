import React,{useMemo,useState} from 'react';import {createRoot} from 'react-dom/client';import './style.css';
type Order={id:string;channel:string;region:string;total:number;status:string;retry:number;timeline:string[]};
const seed:Order[]=[
{id:'PED-1042',channel:'Shopify',region:'Sudeste',total:289.8,status:'Etiqueta gerada',retry:0,timeline:['Recebido','Validado','Estoque reservado','Enviado ao ERP','Etiqueta gerada']},
{id:'PED-1043',channel:'VTEX',region:'Sul',total:159.9,status:'Erro ERP',retry:1,timeline:['Recebido','Validado','Estoque reservado','Erro ERP simulado']},
{id:'PED-1044',channel:'Marketplace',region:'Nordeste',total:499,status:'Enviado ao ERP',retry:0,timeline:['Recebido','Validado','Estoque reservado','Enviado ao ERP']}];
function App(){const [orders,setOrders]=useState(seed);const [selected,setSelected]=useState(seed[1]);const [filter,setFilter]=useState('Todos');
const shown=useMemo(()=>orders.filter(o=>filter==='Todos'||o.status===filter),[orders,filter]);
const retry=(id:string)=>{const next=orders.map(o=>o.id===id?{...o,status:'Etiqueta gerada',retry:o.retry+1,timeline:[...o.timeline,'Retry concluído','Etiqueta gerada']}:o);setOrders(next);setSelected(next.find(o=>o.id===id)!);};
const create=()=>{const o:Order={id:'PED-'+(1045+orders.length),channel:'Loja fictícia',region:'Sudeste',total:199.9,status:'Etiqueta gerada',retry:0,timeline:['Recebido','Validado','Estoque reservado','Enviado ao ERP','Etiqueta gerada']};setOrders([o,...orders]);setSelected(o);};
return <main><header><p className="tag">Projeto fictício · C# / ASP.NET Core</p><h1>Hub de Integrações .NET</h1><p>Pedidos, ERP, transportadora, webhooks e retry em uma API demonstrativa. Nenhum dado aqui é real.</p><button onClick={create}>Simular novo pedido</button></header>
<section className="stats"><article><strong>{orders.length}</strong><span>pedidos fictícios</span></article><article><strong>{orders.filter(o=>o.status==='Erro ERP').length}</strong><span>com erro</span></article><article><strong>3</strong><span>limite de retry</span></article></section>
<nav>{['Todos','Etiqueta gerada','Erro ERP','Enviado ao ERP'].map(f=><button className={filter===f?'active':''} onClick={()=>setFilter(f)} key={f}>{f}</button>)}</nav>
<section className="grid"><div className="list">{shown.map(o=><article key={o.id} onClick={()=>setSelected(o)} className={selected.id===o.id?'card selected':'card'}><div><strong>{o.id}</strong><span>{o.channel} · {o.region}</span></div><b>R$ {o.total.toFixed(2).replace('.',',')}</b><em className={o.status.includes('Erro')?'bad':'ok'}>{o.status}</em></article>)}</div>
<aside><h2>{selected.id}</h2><p>{selected.channel} · {selected.region} · retry {selected.retry}/3</p><ol>{selected.timeline.map(t=><li key={t}>{t}</li>)}</ol>{selected.status==='Erro ERP'&&<button onClick={()=>retry(selected.id)}>Reprocessar integração</button>}<h3>API por trás da demo</h3><code>POST /api/orders</code><code>POST /api/orders/{"{id}"}/retry</code><code>POST /api/webhooks/erp</code></aside></section>
<footer>ASP.NET Core 8 · EF Core · PostgreSQL · Docker · xUnit · React TypeScript</footer></main>}
createRoot(document.getElementById('root')!).render(<React.StrictMode><App/></React.StrictMode>);
