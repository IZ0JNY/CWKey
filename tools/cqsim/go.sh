# go.sh nome cosa  (env per radio.py)
HERE=$(cd "$(dirname "$0")" && pwd); N=$1; W=$2; D=/tmp/cqsim/$N; rm -rf $D; mkdir -p $D/home/Documents
export FAKE_SOCK=$D/snd HOME=$D/home PATH=$HERE/bin:$PATH
python3 $HERE/radio.py $D 2>$D/radio.err & P=$!
sleep 1
timeout 170 xvfb-run -a $HERE/../UiShot/bin-ic705/Release/net8.0/UiShot cqauto $W $D ${RADIO:-ic705} $D/tty ${LNG:-it} > $D/out.log 2>&1
kill $P
echo "== $N"; grep -E '^(OK|NO|radio|Unhandled|  [a-z])' $D/out.log; grep -c SOPRA $D/radio.log
