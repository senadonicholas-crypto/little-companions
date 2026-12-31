"""Regressão sem interação com a área de trabalho ou com aplicativos."""
import csv
import json
from dataclasses import replace
from pathlib import Path
from simulacao import Modelo, Identidade

nomes = {"lume":"ChatGPT","ponto":"Codex","gemi":"Gemini","alisio":"Antigravity"}
urls = {"lume":"https://chatgpt.com/","gemi":"https://gemini.google.com/"}
linhas = []
for id, produto in nomes.items():
    def novo():
        m = Modelo({k:Identidade(v,"editor-ficticio-"+k,"teste-"+k,True)
                    for k,v in nomes.items()})
        m.escolher(id,"local",True)
        return m

    def verificar(caso, resposta, esperado, pedidos=()):
        real = m.pedidos
        ok = resposta == esperado and real == list(pedidos)
        linhas.append([id,caso,esperado,resposta,len(pedidos),len(real),str(real),"OK" if ok else "FALHA"])

    abrir = "menu_abrir"
    duplo = "duplo_confirmado"
    um = [(id,produto)]
    for gesto in ["simples","arraste","cancelado","saudação","social","início","abrir_menu","pausa","ocultar"]:
        m = novo()
        verificar(gesto,m.evento(id,gesto,0),"Sem ativação")
    for gesto in [abrir,duplo]:
        m = novo()
        verificar(gesto,m.evento(id,gesto,0),"Pedido simulado",um)
        verificar(gesto+" repetido",m.evento(id,gesto,10),"Repetição bloqueada",um)
        verificar(gesto+" alternado",m.evento(id,duplo if gesto==abrir else abrir,1599),"Repetição bloqueada",um)
        verificar(gesto+" liberado",m.evento(id,gesto,1600),"Pedido simulado",um*2)
    m = novo()
    original = m.catalogo[id]
    for caso, info, aviso in [
        ("remoção",None,"Aplicativo ausente"),
        ("editor",replace(original,editor="outro"),"Editor divergente"),
        ("produto",replace(original,produto="outro"),"Produto divergente"),
        ("sem comprovação",replace(original,pacote_verificado=False),"Identidade sem verificação"),
        ("troca de entrada",replace(original,entrada="nova"),"Confirmação necessária"),
        ("entrada compartilhada",replace(original,entrada="teste-lume" if id!="lume" else "teste-ponto"),"Entrada ambígua")]:
        m = novo()
        m.catalogo[id] = info
        verificar(caso,m.evento(id,duplo,100),aviso)
        m.catalogo[id] = original
        verificar(caso+" corrigido sem consentimento",m.evento(id,abrir,200),"Confirmação necessária")
    m = novo()
    m.catalogo[id] = replace(original,pacote_verificado=False,assinatura_verificada=True)
    m.escolher(id,"local",True)
    verificar("assinatura fictícia",m.evento(id,duplo,1),"Pedido simulado",um)
    for caso, valor in [("arquivo","X:/teste.exe"),("atalho","teste.lnk"),("URL livre","https://example.invalid/"),
                        ("protocolo","codex:"),("argumentos","local --teste"),("objeto",{}),("sem opção",None)]:
        m = novo()
        m.carregar(json.dumps({id:valor}))
        verificar(caso,m.evento(id,abrir,1),"Escolha inválida ou ausente")
    for caso, texto in [("sem arquivo",None),("truncado","{"),("chave desconhecida",'{"outro":"local"}'),
                        ("chave repetida",json.dumps({id:"local"})[:-1]+','+json.dumps({id:"web"})[1:])]:
        m = novo()
        verificar(caso,m.carregar(texto),"Configuração inválida")
        verificar(caso+" bloqueio",m.evento(id,abrir,1),"Escolha inválida ou ausente")
    m = novo()
    verificar("bandeja",m.evento(id,"restaurar",0),"Revalidado")
    m.catalogo[id] = None
    verificar("bandeja com remoção",m.evento(id,"restaurar",1),"Aplicativo ausente")
    m = novo()
    verificar("reinício",m.carregar(json.dumps({id:"local"}))[id],"Válido")
    verificar("JSON sem nova autorização",m.evento(id,duplo,1),"Confirmação necessária")
    m = novo()
    m.catalogo[id] = None
    verificar("sem troca automática",m.evento(id,duplo,1),"Aplicativo ausente")
    if id in urls:
        verificar("site proposto",m.escolher(id,"web"),"Confirmação necessária")
        verificar("site sem aceite",m.evento(id,abrir,2),"Confirmação necessária")
        verificar("preferência confirmada",m.escolher(id,"web",True),"Confirmado")
        verificar("site escolhido",m.evento(id,duplo,3),"Pedido simulado",[(id,urls[id])])
    else:
        verificar("site proibido",m.escolher(id,"web",True),"Escolha inválida ou ausente")
        verificar("site bloqueado",m.evento(id,duplo,3),"Escolha inválida ou ausente")

with Path(__file__).with_name("resultados.csv").open("w",newline="",encoding="utf-8-sig") as arquivo:
    writer=csv.writer(arquivo,delimiter=";")
    writer.writerow(["Mascote","Cenário","Esperado","Obtido","Pedidos esperados","Pedidos obtidos","Destino simulado acumulado","Resultado"])
    writer.writerows(linhas)
for id in nomes:
    grupo=[l for l in linhas if l[0]==id]
    print(id,len(grupo),sum(l[-1]=="OK" for l in grupo))
falhas=[l for l in linhas if l[-1]!="OK"]
print(len(linhas),len(falhas),falhas[:2])
raise SystemExit(bool(falhas))
