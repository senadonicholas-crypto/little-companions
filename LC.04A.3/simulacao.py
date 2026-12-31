"""Modelo isolado. Identidades fictícias, eventos lógicos e relógio em ms."""
import json
from dataclasses import dataclass

APPS = dict(lume="ChatGPT", ponto="Codex", gemi="Gemini", alisio="Antigravity")
SITES = dict(lume="https://chatgpt.com/", gemi="https://gemini.google.com/")

@dataclass(frozen=True)
class Identidade:
    produto: str
    editor: str
    entrada: str
    pacote_verificado: bool = False
    assinatura_verificada: bool = False

def unicos(pares):
    obj = {}
    for k, v in pares:
        if k in obj:
            raise ValueError("chave repetida")
        obj[k] = v
    return obj

class Modelo:
    def __init__(self, catalogo):
        self.catalogo = catalogo
        self.escolhas = {}
        self.consentimento = {}
        self.ultimo = {}
        self.pedidos = []

    def validar(self, id):
        if id not in APPS:
            return None, "Mascote desconhecido"
        modo = self.escolhas.get(id)
        if modo == "web" and id in SITES:
            return SITES[id], "Válido"
        if modo != "local":
            return None, "Escolha inválida ou ausente"
        info = self.catalogo.get(id)
        if not info:
            return None, "Aplicativo ausente"
        if not info.entrada or any(
            outro != id and registro and registro.entrada == info.entrada
            for outro, registro in self.catalogo.items()
        ):
            return None, "Entrada ambígua"
        if info.produto != APPS[id]:
            return None, "Produto divergente"
        if info.editor != "editor-ficticio-" + id:
            return None, "Editor divergente"
        if info.pacote_verificado is not True and info.assinatura_verificada is not True:
            return None, "Identidade sem verificação"
        return info, "Válido"

    def carregar(self, texto):
        self.consentimento.clear()
        self.escolhas.clear()
        try:
            obj = json.loads(texto, object_pairs_hook=unicos)
            if not isinstance(obj, dict) or not obj.keys() <= APPS.keys():
                raise ValueError()
        except (ValueError, TypeError, RecursionError):
            return "Configuração inválida"
        self.escolhas.update(obj)
        return {id: self.validar(id)[1] for id in APPS}

    def escolher(self, id, modo, confirmar=False):
        self.consentimento.pop(id, None)
        self.escolhas[id] = modo
        alvo, motivo = self.validar(id)
        if alvo is None:
            return motivo
        if not confirmar:
            return "Confirmação necessária"
        self.consentimento[id] = alvo
        return "Confirmado"

    def evento(self, id, gesto, ms):
        if gesto not in ("menu_abrir", "duplo_confirmado", "restaurar"):
            return "Sem ativação"
        alvo, motivo = self.validar(id)
        if alvo is None:
            self.consentimento.pop(id, None)
            return motivo
        if self.consentimento.get(id) != alvo:
            self.consentimento.pop(id, None)
            return "Confirmação necessária"
        if gesto == "restaurar":
            return "Revalidado"
        if id in self.ultimo and ms - self.ultimo[id] < 1600:
            return "Repetição bloqueada"
        self.ultimo[id] = ms
        self.pedidos.append((id, alvo.produto if isinstance(alvo, Identidade) else alvo))
        return "Pedido simulado"
