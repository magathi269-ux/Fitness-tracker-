import os,tempfile,unittest
os.environ["BETTERME_DB"]=tempfile.mktemp(suffix=".sqlite")
os.environ["SUPABASE_URL"]=""
os.environ["SUPABASE_ANON_KEY"]=""
os.environ["OPENAI_API_KEY"]=""
from fastapi.testclient import TestClient
from main import app,video_id
class ApiTests(unittest.TestCase):
    def setUp(self):
        self.c=TestClient(app)
    def user(self,email):
        r=self.c.post("/auth/register",json={"email":email,"password":"secure-pass123"})
        self.assertEqual(r.status_code,200,r.text);return {"Authorization":"Bearer "+r.json()["token"]}
    def test_flow(self):
        a=self.user("a@example.com");b=self.user("b@example.com")
        self.assertEqual(self.c.get("/state").status_code,401)
        state=self.c.get("/state",headers=a).json()
        state["profile"]["name"]="J"
        state["entries"]=[{"kind":"workout","value":20,"label":"Pilates","date":"2026-12-31","id":"one"}]
        state["schedule"]=[{"id":"s","title":"Pilates","date":"2027-01-01","time":"17:00","exercises":["Bridge 10 reps"],"url":"","completed":False}]
        state["pins"]=[{"title":"Movement","board":"Vision","url":"https://example.com","note":"try","image":""}]
        self.assertEqual(self.c.put("/state",headers=a,json=state).status_code,200)
        self.assertEqual(self.c.get("/state",headers=a).json()["profile"]["name"],"J")
        self.assertEqual(self.c.get("/state",headers=b).json()["entries"],[])
        reply=self.c.post("/chat",headers=a,json={"text":"I feel tired"}).json()
        self.assertEqual(reply["mode"],"local");self.assertIn("Rest",reply["reply"])
        self.assertEqual(len(self.c.get("/state",headers=a).json()["messages"]),2)
        state["entries"][0]["value"]=-1
        self.assertEqual(self.c.put("/state",headers=a,json=state).status_code,422)
        self.assertEqual(self.c.delete("/state",headers=a).status_code,200)
        self.assertEqual(self.c.get("/state",headers=a).json()["entries"],[])
        self.assertEqual(self.c.post("/auth/logout",headers=a).status_code,200)
        self.assertEqual(self.c.get("/state",headers=a).status_code,401)
    def test_login(self):
        self.user("login@example.com")
        self.assertEqual(self.c.post("/auth/login",json={"email":"login@example.com","password":"wrongpass"}).status_code,401)
        self.assertEqual(self.c.post("/auth/login",json={"email":"login@example.com","password":"secure-pass123"}).status_code,200)
    def test_import_validation(self):
        self.assertEqual(video_id("https://youtu.be/abcdefghijk"),"abcdefghijk")
        self.assertEqual(video_id("https://www.youtube.com/watch?v=abcdefghijk"),"abcdefghijk")
        a=self.user("import@example.com")
        self.assertEqual(self.c.post("/import",headers=a,json={"url":"https://evil.test/abcdefghijk"}).status_code,422)
        from unittest.mock import patch
        import httpx
        with patch("main.httpx.get",side_effect=httpx.ConnectError("offline")):
            r=self.c.post("/import",headers=a,json={"url":"https://youtu.be/abcdefghijk","transcript":"Squat 10 reps\nRest 20 sec"})
        self.assertEqual(r.status_code,200);self.assertEqual(r.json()["exercises"],["Squat 10 reps","Rest 20 sec"])
    def test_invalid_pin(self):
        a=self.user("pins@example.com");s=self.c.get("/state",headers=a).json();s["pins"]=[{"title":"Bad","url":"javascript:alert(1)"}]
        self.assertEqual(self.c.put("/state",headers=a,json=s).status_code,422)
if __name__=="__main__":unittest.main()
