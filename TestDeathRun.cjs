const fs=require('node:fs'),assert=require('node:assert/strict')
const html=fs.readFileSync('Midnight.html','utf8')
const source=html.slice(html.indexOf('function counter()'),html.indexOf('function monitor('))
const count=new Function(source+';return counter')()
const round='This round is taking place at Hotel (28) and the round type is Classic'
for(const [seconds,gap,won,expected] of [[29,5,false,0],[59,2,false,0],[60,2,false,1],[29,6,false,1],[29,0,true,1],[180,1,false,0]]){
 const event=(s,m)=>'2026.12.28 '+new Date(s*1000).toISOString().slice(11,19)+' Debug      -  '+m+'\n'
 const log=event(0,round)+event(seconds-gap,'[DEATH][last]')+event(seconds,'RoundOver')+event(seconds,'Round was valid.')+event(seconds+1,won?'Player Won, not killer':'Player lost, not killer')
 assert.equal(count()(Buffer.from(log)),expected)
}
console.log('PASS HTML')
if(process.argv[2]){
 const before=new Function(source.replace('(time-started<60000?5000:1000)','1000')+';return counter')()
 let buffer='',n=0,changes=0
 for(const line of fs.readFileSync(process.argv[2],'utf8').split('\n')){
   if(line.includes(' -  This round is taking place at '))buffer=''
   buffer+=line+'\n'
   if(/ -  Player (lost|Won),/.test(line)){
      n++
      const bytes=Buffer.from(buffer)
      const a=before()(bytes),b=count()(bytes)
      if(a!==b){changes++;console.log(line.slice(11,19),a,b)}
      if(line.includes('Player Won,'))assert.equal(a,b)
      buffer=''
   }
 }
 console.log({n,changes})
}
