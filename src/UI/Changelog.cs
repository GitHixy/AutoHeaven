namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoHeaven.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.69", "Last stop before 1.0", [
            new(NoteKind.Improved, "From floor 51: when VBM stays in an attack, the bot now walks out after 0.45 seconds instead of at the last moment."),
            new(NoteKind.Fixed, "Shuffling half a yalm to and fro inside an attack no longer counts as leaving it: the bot steps in and walks out."),
            new(NoteKind.Fixed, "The walk away from an attack, or from a monster that blows up as it dies, starts at once instead of waiting seconds for a route."),
            new(NoteKind.Fixed, "After an Alteration, the bot stopped 10 yalms from the small monsters that die in one hit and turned back. It now walks right up to them."),
            new(NoteKind.Improved, "A Serenity found with the exit already open is kept for the next floor, unless three are held."),
        ]),
        new("0.1.68", "Why it does that", [
            new(NoteKind.Added, "The overlay lists the last five decisions and why: a coffer opened or left, a rest, a dodge, a defensive, a pomander used or kept. What still holds is lit, the rest goes faint. It can be turned off in Settings."),
            new(NoteKind.Added, "The overlay's height can be dragged, and NOW, DANGER and EchoAI fold away with a click on their title. The list of decisions stays in sight."),
            new(NoteKind.Improved, "After a revival nothing new is woken until the Weakness is over, unless you're late. About 4 in 10 fights begun right after getting up ended in another knock-out."),
            new(NoteKind.Fixed, "Tanks: the interrupt goes before the defensives on a room-wide blast such as Quake. Their animations could take up the whole cast."),
            new(NoteKind.Fixed, "A monster asleep in the only corridor to the exit could stop the walk for two minutes. The straight way is now taken when there is no way round."),
            new(NoteKind.Fixed, "Standing still in a doorway with the exit open, the character walked on into the wrong room. It now heads for the exit."),
            new(NoteKind.Fixed, "Ranged jobs kept trying to shoot a monster the game says is out of sight. They now walk round until it shows."),
        ]),
        new("0.1.67", "Lethargy and stuns", [
            new(NoteKind.Fixed, "Attacks slowed by Lethargy: after leaving the area, the character was taken for stuck and walked back into it before it landed. It now waits outside."),
            new(NoteKind.Fixed, "Every kind of stun, sleep and petrification is recognised. An unknown one was taken for a wall in the way, and the tries to reach cover were wasted on it."),
            new(NoteKind.Fixed, "A death to an attack without a cast is put down to the monster that landed it, not to one killed earlier on the floor."),
            new(NoteKind.Fixed, "With the map hidden, the character stopped on its way for monsters it avoids on purpose, and then went to another room, back and forth."),
        ]),
        new("0.1.66", "NPCs outside the view", [
            new(NoteKind.Fixed, "The entrance, the appraiser, the shops and the innkeeper are talked to even when the camera faces another way. The game refused, and the character stood there trying again and again."),
        ]),
        new("0.1.65", "Safer walks and Hyper-Potions", [
            new(NoteKind.Fixed, "On the way to a hiding place, the character waits for another attack that is about to land across it, instead of running through it."),
            new(NoteKind.Fixed, "With nothing left to fight and the Beacon of Passage still closed, the character walks to another room. It now stops as soon as a monster is in sight there, and pulls from a distance. It used to walk right up to the group and wake them all."),
            new(NoteKind.Added, "Hyper-Potions in your bag are counted and drunk like Super-Potions and Max-Potions, and the one that heals you most goes first. If you're saving them for Eureka Orthos, leave them out of your bag. Suggested by players."),
            new(NoteKind.Fixed, "With no room left for one more magicite, title runs use one to take the one in a silver coffer. The character walked off before using it, and the coffer was left behind. It now stands still until it's done."),
            new(NoteKind.Improved, "With the Beacon of Passage open, a lone sleeping monster that can't be passed without waking it is pulled from range first, instead of being walked into. Tanks taking packs still walk in. Reported by a player."),
            new(NoteKind.Improved, "Going back and forth against the same wall with nothing to fight in reach, the character goes to another room after 20 seconds, instead of trying the same spot again."),
        ]),
        new("0.1.64", "Heavenly Naga, and tanks in deadly attacks", [
            new(NoteKind.Fixed, "Heavenly Naga (51-54): the character steps out of Calcifying Mist's reach as soon as the cast starts, and still turns away at the end when close. It only turned away in the last second and a half, and being petrified there ends the run. Reported by a player."),
            new(NoteKind.Fixed, "Tanks, from floor 51 on: when BossMod stops just inside an attack on the ground, the character walks out of it by itself in a fight too, as it already did on the other jobs. These attacks can kill a tank at full HP."),
        ]),
        new("0.1.63", "Run time and coffers left behind", [
            new(NoteKind.Added, "The overlay shows how long the title run has taken so far, next to the floor. Only the time inside counts, not the breaks between sessions."),
            new(NoteKind.Fixed, "A coffer next to the way out could be left behind without a way to it being looked for, when another coffer had just been given up. Reported by a player."),
            new(NoteKind.Improved, "After a magicite has killed the whole floor, the character may pass a few spots where a trap could be to reach the coffers left, with 80% HP or more. A single one used to be enough to leave them."),
            new(NoteKind.Improved, "Viper, Reaper and Samurai use their ranged attack while they wait for a monster to come, or keep away from one on purpose. They used to stand there doing nothing."),
        ]),
        new("0.1.62", "Corners, Pox and dodging", [
            new(NoteKind.Fixed, "In a fight, a monster close enough to hit but out of sight behind a corner is walked around to. The character could stand there taking hits without fighting back."),
            new(NoteKind.Fixed, "With Accursed Pox, HP doesn't come back by resting: the character no longer stops to wait for it, and uses potions instead."),
            new(NoteKind.Fixed, "Ring-shaped attacks aimed at us on normal floors: the character goes to the safe middle at its real size, or out of the ring when that is closer."),
            new(NoteKind.Improved, "Getting out of a cone takes the shortest way out, not always the monster's back, and never through the cone."),
            new(NoteKind.Fixed, "BossMod could stop working while the next floor was loading, and the run stood still until it was reloaded."),
        ]),
        new("0.1.61", "Shared core update", [
            new(NoteKind.Improved, "Shared core updated along with the other plugins. Nothing changes in this dungeon."),
        ]),
        new("0.1.60", "Groups on the way out", [
            new(NoteKind.Fixed, "Two or more monsters asleep halfway to the open exit are now pulled out from range one by one, like those right next to it. The character could walk past them and wake both. For damage dealers and healers, and tanks where they fight one at a time. Reported by a player."),
        ]),
        new("0.1.59", "Steadier on the way out", [
            new(NoteKind.Improved, "Tanks never fight a Heavenly Onryo together with another monster."),
            new(NoteKind.Improved, "Tanks that take packs pull apart the monsters by the exit when one of them has to be fought alone."),
            new(NoteKind.Fixed, "Going for a monster asleep on the way to the exit, it could pick it, drop it and pick it again several times a second. The one it chose now stays chosen."),
            new(NoteKind.Fixed, "Running into the same wall again with the exit already open, it now walks to the exit by itself the second time, and one possible trap on the way no longer stops it."),
            new(NoteKind.Improved, "Warriors, Dark Knights and Gunbreakers on the deep floors kill monsters under a Witching one at a time when there are three or more, so fewer are left when it wears off."),
            new(NoteKind.Fixed, "Moving a fight off the path of a monster that walks about no longer stops working after a few times on the same floor."),
            new(NoteKind.Fixed, "Hidden from one attack while another one is cast on us: it chose a way out but stood still. It now walks out of it."),
            new(NoteKind.Fixed, "Tanks no longer walk up to a monster to interrupt it on floors where abilities are blocked: they go straight to cover."),
        ]),
        new("0.1.58", "Hoards and coffers", [
            new(NoteKind.Fixed, "On its way to the Accursed Hoard it walked past sleeping monsters and only fought once attacked. They are now pulled out from range first, one at a time."),
            new(NoteKind.Fixed, "A revealed Accursed Hoard that went out of sight for a moment, during a fight or around a corner, was taken for dug up and left there. It is now gone back to."),
            new(NoteKind.Added, "A magicite kills the whole floor and opens the exit at once: it now looks for coffers in the rooms left before leaving, with ten minutes to spare in the set."),
            new(NoteKind.Improved, "Tanks too open the gold coffers with no monster next to them before the next pack, up to 30 yalms away."),
            new(NoteKind.Fixed, "With the set running late, a gold coffer right next to us was chosen and then dropped a moment later, and not tried again. It is now opened, before the next fight."),
        ]),
        new("0.1.57", "A clear shot", [
            new(NoteKind.Fixed, "Pulls from range with a corner or something small in the way: it stood there trying to shoot, sometimes twice from the same spot. The game is now asked whether the monster is in sight before stopping, and a refused shot is tried again from closer."),
            new(NoteKind.Fixed, "Two pulled instead of one: a patrol that walked in just as the first shot went at another monster became the new target, and both came. The one already being shot at is now kept."),
            new(NoteKind.Improved, "Everyone but tanks: gold coffers with no monster next to them are opened before the next fight, and so are silver ones."),
            new(NoteKind.Fixed, "Hoard sacks: with the last one appraised, the appraiser's list could stay open and it kept clicking on it for up to two minutes. It closes it after 3 seconds."),
            new(NoteKind.Improved, "When a fight ends rooms away from where it began, it goes back for the coffers left there: from up to 80 yalms instead of 45, if the way wakes nobody."),
            new(NoteKind.Improved, "Title runs: silver coffers off the way are fetched to the last floors while there is room for a magicite, when no monster is near them and HP is nearly full. It used to stop at floor 60. Ranged jobs shot at the next monster in sight and left up to twice as many shut as tanks."),
        ]),
        new("0.1.56", "Guarded coffers", [
            new(NoteKind.Fixed, "A gold coffer with a single monster asleep next to it, once the exit is open: when that monster could not be pulled, the same pull was tried again and again. It is now left after the first try."),
        ]),
        new("0.1.55", "More gold coffers", [
            new(NoteKind.Added, "Gold coffers with one or two monsters asleep next to them are no longer left behind once the exit is open: everyone but tanks pulls them away one by one first, with 10 minutes to spare and 70% HP, up to floor 70."),
            new(NoteKind.Fixed, "Ranged pulls: when the game refused the shot because something small was in the way, the same spot was tried again for up to 20 seconds. Now it steps closer."),
        ]),
        new("0.1.54", "The dangerous ones first", [
            new(NoteKind.Fixed, "Heavenly Mammoth (floors 74-77): Tusk Butt, which hits for most of your HP with no cast right after Wooly Inspiration, is now stepped away from."),
            new(NoteKind.Improved, "Who dies first: with several monsters on you, the one that hits hardest for the HP it has left. How hard each one hits comes from the fight recordings players share. Two asleep together: the harder one is pulled out first."),
            new(NoteKind.Improved, "Melee, ranged and casters: a patrol walking about in the same room as sleeping monsters is pulled first, before it joins the fight halfway."),
            new(NoteKind.Fixed, "Ranged jobs turning round before a sleeping monster no longer stop in the way of a patrol."),
            new(NoteKind.Improved, "Gold coffers in other rooms, with the exit open and time to spare, are now fetched on every floor, the deepest too, when no monster is near them nor on the way. Runs that reach the hard sets with more pomanders get through them more often."),
            new(NoteKind.Added, "Bard, Machinist and Dancer use Peloton between fights while Sprint is on cooldown."),
            new(NoteKind.Added, "Skills nobody was pressing: Troubadour (Bard), Equilibrium and Shake It Off (Warrior), Bulwark and Divine Veil (Paladin), Dark Missionary (Dark Knight), Heart of Light (Gunbreaker), Manaward (Black Mage), Addle (casters) and Second Wind (melee)."),
        ]),
        new("0.1.53", "The right save slot", [
            new(NoteKind.Fixed, "Continue a run you started yourself: it suggested the slot of the bot's last run even when that run was over, and the game won't open that one. It now suggests the other slot, and a wrong pick can be corrected."),
            new(NoteKind.Fixed, "Going to an inn: the trip could stop in front of the innkeeper and give up instead of asking for the room."),
        ]),
        new("0.1.52", "Home after the run", [
            new(NoteKind.Added, "After a lost title run, or at the end of a run plan, the bot can stop and go home, to an inn you pick or to your Free Company's house. It needs Mapping the Realm. It's new and hasn't been tried in every city yet: if a trip fails, it stays where it is and says so."),
            new(NoteKind.Fixed, "The dungeon's last floor now counts as cleared when you use its exit yourself with the bot running."),
        ]),
        new("0.1.51", "Short steps in boss fights", [
            new(NoteKind.Fixed, "Turning away from a boss's gaze: since the last few versions the short step was cancelled as soon as it began, so Neuro Squama (floor 20) and Eye of the Fire (floor 50) could catch you. The same went for short dodges in boss fights."),
        ]),
        new("0.1.50", "Tanks let monsters sleep", [
            new(NoteKind.Fixed, "Tanks: Reprisal no longer goes off with a monster asleep in its reach, which it woke up. Area attacks wait too while two or more sleep in reach. Reported by a player."),
        ]),
        new("0.1.49", "Tanks and crowded rooms", [
            new(NoteKind.Improved, "Tanks from floor 51: with three or more other monsters within 18 yalms, one is pulled out from range and fought away from the rest, instead of "
                + "in the middle of them. If a fight starts there, the tank backs away the way it came. Packs stay as they were. Reported by a player."),
            new(NoteKind.Fixed, "Tanks taking packs: after pulling a Quivering Coffer from range, they now back away from the others with it."),
        ]),
        new("0.1.48", "Coffers, mimics and altered rooms", [
            new(NoteKind.Added, "Title runs, three magicites held: silver coffers are still opened, and if there's another magicite inside, one that isn't an Elder is used "
                + "to make room. It clears the floor and the coffer's takes its place. Suggested by a player."),
            new(NoteKind.Improved, "The Korrigans an Alteration makes are killed first: they die in a hit and count for the Beacon like any other monster. Suggested by a player."),
            new(NoteKind.Improved, "Quivering Coffers are pulled one at a time from range when others sleep next to them, by tanks too. Reported by a player."),
            new(NoteKind.Fixed, "With three of a pomander held, a coffer's one was sometimes left behind after VBM used one to make room, or for the next fight. Now that coffer comes first. Reported by a player."),
            new(NoteKind.Fixed, "A Concealment used to make room for a coffer's one started the walk to the Beacon and left the coffer. Reported by a player."),
            new(NoteKind.Improved, "The wait for a dead monster's kill to count is only for when the Beacon is close to opening."),
            new(NoteKind.Improved, "Bug reports also carry the log lines from before the last death, unless the game was restarted since."),
        ]),
        new("0.1.47", "Pomanders used by VBM or by hand count", [
            new(NoteKind.Fixed, "A pomander used by hand, or by VBM's own setting to make room for a coffer's, went unnoticed, and a second one could follow for nothing "
                + "(an Intuition for a hoard already shown). Now it counts as used on that floor. Reported by a player."),
        ]),
        new("0.1.46", "Dodging right after a pomander", [
            new(NoteKind.Fixed, "A dodge that started right after a pomander took the short pause it causes for a wall, and gave up the right way out. Reported by a player."),
        ]),
        new("0.1.45", "Clemency, and coffers when late", [
            new(NoteKind.Added, "Paladin: Clemency in a fight, under 50% HP when no instant potion is about to be ready and under 35% in any case. Before, it was "
                + "only cast between fights. Reported by a player."),
            new(NoteKind.Fixed, "Title runs from floor 71, behind schedule: gold coffers were ignored for the rest of the floor, even right next to the way. Now those "
                + "within a few steps are always opened, and those a little farther with 5 minutes or more to spare. Reported by a player."),
            new(NoteKind.Fixed, "Title runs from floor 71: with one coffer guarded by sleeping monsters, the free ones nearby were left too. Now the free gold ones "
                + "are opened, with 5 minutes or more to spare."),
        ]),
        new("0.1.44", "Gold coffers by the way out", [
            new(NoteKind.Fixed, "Title runs from floor 71: with the Beacon open, gold coffers more than about 5 yalms off the way were left behind, "
                + "even with plenty of time in the set. Now they're opened with 5 minutes or more to spare, when nothing is asleep near them. Reported by a player."),
        ]),
        new("0.1.43", "Waiting for the kill to count", [
            new(NoteKind.Fixed, "Monsters that blow up as they die count as killed about 2 seconds later. With the Beacon still closed, the bot could start "
                + "another fight in between for nothing. Now it waits for that kill to count. Suggested by a player."),
            new(NoteKind.Fixed, "The Raising switch in the pomander settings: turned off, one was still used early on a title run. Now it stays in the bag until HP "
                + "gets low in a fight. Reported by a player."),
            new(NoteKind.Improved, "The pomander settings say what they do, and warn that VBM's own automatic pomanders should be off while the plugin's are on."),
        ]),
        new("0.1.42", "Shields for four more jobs", [
            new(NoteKind.Added, "Reaper, Summoner, Samurai and Pictomancer now use their own shield in every fight: Arcane Crest, Radiant Aegis, "
                + "Third Eye (Tengentsu) and Tempera Coat. Before, plain attacks never set them off. Asked by a player."),
        ]),
        new("0.1.41", "EchoAI watches the patrols", [
            new(NoteKind.Added, "EchoAI follows the monsters that walk about and learns their rounds on the floor. When one is about to come within reach of a fight with one or two monsters, the fight moves off its path before it joins. The overlay says which one is coming and in how many seconds. A tank taking packs still takes them."),
            new(NoteKind.Fixed, "Moving a fight away from sleeping monsters: once at the quiet spot, VBM could walk you straight back next to them. Now you stay there until the monster has come to you. And the spot is no longer picked next to another monster that sleeps."),
            new(NoteKind.Improved, "When turning off BossModReborn takes some of VBM's functions away, the plugin now says so and how to fix it, instead of only that VBM isn't answering. Reported by a player."),
            new(NoteKind.Improved, "An answer to one of your bug reports is now hard to miss: a pulsing bar across the overlay and the main window, until you click it to read."),
            new(NoteKind.Fixed, "With Mapping the Realm, on the first floor with a new layout VBM could be without a map of the walls for half a minute, and get stuck on the rocks in the middle of rooms. Now it waits for the floor to be in place, and tries again sooner. Reported by a player."),
        ]),
        new("0.1.40", "Let them sleep", [
            new(NoteKind.Added, "Cinematic camera: twelve new shots. Zooms out and in, from the floor up, straight down; in a fight what the monster sees, over its shoulder, a duel from the side; on a boss its entrance, the whole room from above and one for the victory."),
            new(NoteKind.Fixed, "Tanks: with one or two monsters on you, area attacks could wake others sleeping right next to the fight, most of all a Warrior's under Raw Intuition or Bloodwhetting. Now they hit one at a time there, unless the plan has room for the ones asleep. Reported by a player."),
        ]),
        new("0.1.39", "The camera follows the run", [
            new(NoteKind.Fixed, "The cinematic camera's key works only while this plugin is running, and the camera goes off when the run ends. With the same key set in several of the plugins, one that wasn't playing could answer."),
        ]),
        new("0.1.38", "Straight out of attacks", [
            new(NoteKind.Fixed, "With Mapping the Realm, a short step out of an attack could turn into a jump: it backed up into the attack for the run-up first. Now, with nothing in the way, it walks straight out."),
        ]),
        new("0.1.37", "The gold next to the silver", [
            new(NoteKind.Fixed, "With the aetherpool at 99/99 silver coffers are left, but while one was the closest, the gold ones nearby were skipped too, even one it was already walking to. Now the free gold ones are opened. Reported by a player."),
        ]),
        new("0.1.36", "Cinematic camera", [
            new(NoteKind.Added, "Cinematic camera: pick a key in Settings, BossMod and feedback, and press it to film the bot. The camera cuts between seven kinds of shot. The interface goes away: what's left is the fight's numbers, your HP and the target's, and a panel with what the bot is doing. The key again brings everything back. It changes only the picture, not how the bot plays."),
            new(NoteKind.Fixed, "With Mapping the Realm doing the walking, it could run into the wall beside a door and stay there. The map of the walls we draw for VBM showed the sides of a doorway as open ground: now only its middle is, and VBM goes through there. Reported by a player."),
            new(NoteKind.Fixed, "Maps already drawn that way are drawn again on their own, once, the first time you're on those floors. VBM uses the new one from the next time you enter."),
        ]),
        new("0.1.35", "A room of mimics", [
            new(NoteKind.Changed, "The pomander of Alteration was never used, so with three held the next one stayed in its coffer. On title runs one of three is now used when the next floor is among floors up to 58: it turns one room there into mimics or mandragoras. Never before a boss, never with a Flight, and not when the set runs late."),
            new(NoteKind.Improved, "On a floor changed that way a Fortune goes first, so the mimics can leave coffers."),
            new(NoteKind.Improved, "Tanks pull nothing more in while they fight a mimic (the Quivering Coffers)."),
            new(NoteKind.Improved, "The mandragoras an Alteration makes never attack first, so it no longer goes round them or counts them as guards."),
        ]),
        new("0.1.34", "One at a time down there", [
            new(NoteKind.Changed, "Tanks now always fight one monster at a time from floor 71, however many defensives are ready. In the recorded runs tanks there died almost four times as often per monster with two or more on them as with one."),
        ]),
        new("0.1.33", "The next room's gold", [
            new(NoteKind.Improved, "About a quarter of the gold coffers were in rooms it never walked into. With the exit open and at least 10 minutes to spare, it now fetches the free ones close by, for more pomanders. Only when no monster is asleep around them or on the way, and no possible trap either. Up to floor 60. Suggested by a player."),
            new(NoteKind.Improved, "With three pomanders of Witching the next one stays in its coffer, and on many floors it held three without using any. Holding three, it now uses one on two monsters instead of waiting for three. Not while a tank takes packs. Suggested by a player."),
            new(NoteKind.Changed, "Mapping the Realm (2.0 or later) now does the walking in place of vnavmesh. Install it, then turn vnavmesh off: the setup guide has its repository and reminds you when both are on. If you only have vnavmesh, everything works as before."),
            new(NoteKind.Added, "VBM draws the walls and pillars of a floor with vnavmesh, and without it would walk into them. With Mapping the Realm, the plugin now draws that map for it."),
            new(NoteKind.Added, "A badge in the overlay tells what walks and whether the ground here is ready (its mesh), still being built or missing."),
            new(NoteKind.Fixed, "On the way to the open exit, a walk cut short by a fight counted as being stuck. After three of them it could stand still for up to a minute."),
        ]),
        new("0.1.32", "Quiet feet", [
            new(NoteKind.Improved, "Monsters that hear: it walked past them until a fight began, then ran and woke them too. Now it keeps walking near them in a fight as well, and runs as soon as a monster casts, there's something to get away from, or HP is under 50%. Not for tanks taking packs. Reported by a player."),
            new(NoteKind.Improved, "The last pomander of Strength was kept for the boss even with the set about to run out. With seven minutes left and the boss not reached, it is used at once: it lasts to the end of the set. Suggested by a player."),
        ]),
        new("0.1.31", "Gold after getting stuck", [
            new(NoteKind.Fixed, "Getting stuck near a coffer switched off all the coffers of that floor, gold ones in other rooms included. Now only those within 20 yalms of that spot are left, and the others we come by are opened. Reported by a player."),
        ]),
        new("0.1.30", "The other way round", [
            new(NoteKind.Fixed, "Damage dealers and healers: when pulling one monster out of a group from range failed, it walked into the group instead. Now it stays out, and Machinist, Bard and Dancer send the first shot themselves when VBM doesn't."),
            new(NoteKind.Improved, "Big groups, such as treasure rooms: when one monster can't be pulled out on its own, it tries from a tighter spot and then another monster of the group, before anyone walks in among them. Reported by a player."),
            new(NoteKind.Fixed, "In a room with a block in the middle and possible traps all along one side, it stood there and then walked over them. Now it looks for the way round the other side first, up to 40 yalms longer, as long as that wakes no more monsters. Reported by a player."),
            new(NoteKind.Improved, "Resting, or waiting out a trap's debuff, with a monster close by: it goes to a quiet spot first, and moves again when one comes along. Reported by a player."),
        ]),
        new("0.1.29", "Time for gold", [
            new(NoteKind.Improved, "Gold coffers with the way out open: a longer walk for them, up to 50 yalms instead of 25, before the deep floors and with 10 minutes or more to spare in the set. Still not with monsters asleep around them or on the way. Suggested by a player."),
        ]),
        new("0.1.28", "Not when you're nearly out", [
            new(NoteKind.Fixed, "Tanks: an attack to run or hide from (the Orthos Kelpie's Bloody Puddle, the Heavenly Naga's Baleful Roar) used the invulnerability two seconds before it landed, even when you were about to get out of it. Now it's kept if you get there in time. Reported by a player."),
        ]),
        new("0.1.27", "Eyes on the target", [
            new(NoteKind.Fixed, "Every job but the tanks: skills that hit several monsters could go off at two sleeping ones up to 25 yalms away instead of at the target, and wake both. Machinist above all, with Checkmate and Double Check. Off the boss floors they now always go at the target."),
            new(NoteKind.Fixed, "Every job but the tanks: in a fight with one monster, a dodge could bring a sleeping one closer, and the next shot went to it. Now the target stays the same until it's dead."),
            new(NoteKind.Fixed, "With three of a pomander already, one is used to take the coffer's. About one time in ten the coffer was then left, because the way out had opened or a monster attacked. Now we go back for it, and none is used for a coffer we can't get back to. Reported by a player."),
        ]),
        new("0.1.26", "Your run, continued", [
            new(NoteKind.Added, "Continue a solo run you started yourself: in the main window, pick its floor and save slot and it becomes the title run. Suggested by a player."),
            new(NoteKind.Fixed, "Started inside a run of yours, the plugin began a new attempt after the set and could reset a save slot. Now it stops there and leaves both saves alone."),
            new(NoteKind.Fixed, "A Pomander of Steel was used for low HP with the last monster already dying. Now it's kept when the fight is about to end, unless HP is under 25%. Reported by a player."),
        ]),
        new("0.1.25", "Magicite from the start", [
            new(NoteKind.Improved, "On a climb, silver coffers off the way are fetched on floors 7-30 too while there's room for a magicite: that's where most of them turn up. Only near full HP and with time on the clock. Suggested by a player."),
        ]),
        new("0.1.24", "Let them sleep", [
            new(NoteKind.Fixed, "Machinist: a skill that splashes could still wake a monster next to the target: the hold came late and ended as the target walked away. Now it covers everything on you and lasts 2 seconds longer."),
        ]),
        new("0.1.23", "No coffer left behind", [
            new(NoteKind.Fixed, "Every job but the tanks: with one coffer left alone because monsters sleep around it, the free ones nearby were left too. Now they're opened."),
            new(NoteKind.Fixed, "Machinist: Checkmate, Double Check and Ricochet splash around the target and woke who slept next to it. They wait until nobody does."),
        ]),
        new("0.1.22", "A card, not a window", [
            new(NoteKind.Improved, "What's new after an update is now a small card in the bottom right corner that leaves by itself, never in a fight. Settings, After an update: the card, the full window, or nothing. Suggested by a player."),
            new(NoteKind.Fixed, "With a required plugin missing, the main window opened at every login. Now the card says which one, and the window opens only if you ask."),
            new(NoteKind.Improved, "An attack that throws you or draws you in, with a known or possible trap on the way: Arm's Length or Surecast goes up just before it lands, if ready."),
        ]),
        new("0.1.21", "Out first, then the pomander", [
            new(NoteKind.Fixed, "Using a pomander roots you for about a second and a half, and it could happen in the middle of a dodge, with the attack about to land. Now it waits until you're out."),
            new(NoteKind.Improved, "A death is put down to the attack that really landed, so the right one is learned from."),
        ]),
        new("0.1.20", "Let them sleep", [
            new(NoteKind.Fixed, "Dodging and backing away from a pack wake fewer monsters: it turns back sooner when it nears sleeping ones, and takes the quieter way out of an attack when there's time."),
            new(NoteKind.Improved, "EchoAI's part of the overlay is calmer: a smooth line that turns red only from 30% risk, and a window that no longer changes height during fights."),
            new(NoteKind.Improved, "When EchoAI sees danger, a tank's short defensive and a spare instant potion can go in a little sooner. It's a small help, and it's still learning."),
        ]),
        new("0.1.19", "Around the traps, in a fight too", [
            new(NoteKind.Fixed, "In a fight, a monster behind possible traps: the way around them was found but never walked, and it kept throwing ranged attacks from where it stood. Now it walks there. Reported by a player."),
            new(NoteKind.Improved, "Fight recordings say where an attack is aimed and when a monster is stunned, asleep, bound or slowed, and no longer count damage given back to a monster as damage to you."),
        ]),
        new("0.1.18", "The short way out", [
            new(NoteKind.Fixed, "A dodge could leave a safe spot and run through the attack to get behind the monster. With no time for that it now takes the nearest way out."),
            new(NoteKind.Improved, "Tanks, floors 61-70: still inside an area as it lands, under 85% HP, the invulnerability goes up in the last second."),
            new(NoteKind.Improved, "Up to floor 50, two Raisings and the last Serenity are saved for the deep floors. Low HP still uses one. Suggested by a player."),
            new(NoteKind.Improved, "Two Pomanders of Flight are saved up for the deep floors, where they save the most time. They still go sooner when the set is late. Suggested by a player."),
        ]),
        new("0.1.17", "Idle hands", [
            new(NoteKind.Fixed, "Warrior, on bosses: out of reach under Inner Release it stood there doing nothing. It now throws its axe until it's back in. Reported by a player."),
            new(NoteKind.Fixed, "A walk to the next room could end right on a known trap: it now ends clear of them. Reported by a player."),
            new(NoteKind.Improved, "Two attacks at once: the narrow safe place between them is found sooner."),
            new(NoteKind.Improved, "Floors 61-70: potions go in sooner, as from 71, as long as enough are left for the set."),
        ]),
        new("0.1.16", "Out of the way, on the move", [
            new(NoteKind.Fixed, "Two attacks at once: it stays clear of the first until it lands, then of the second."),
            new(NoteKind.Fixed, "Thrown by a knockback while leaving an area: it picks a new way out from where it lands."),
            new(NoteKind.Improved, "Tanks, on the deep floors: still inside a deadly area as it lands, the invulnerability goes up in the last second."),
            new(NoteKind.Fixed, "Standing still in the doorway between two rooms, and out of combat with nothing in the way: it moves on sooner."),
            new(NoteKind.Improved, "Effects that punish any movement or action (Pyretic): it stands completely still until they end."),
            new(NoteKind.Added, "Fight recordings also hold what the plugin chose to do and what it had at that moment, for EchoAI to learn from. EchoAI still only watches. Settings turn the recordings off."),
        ]),
        new("0.1.15", "Lessons from your reports", [
            new(NoteKind.Fixed, "A gaze and a ground attack together: it no longer looks away so long that the other one lands."),
            new(NoteKind.Fixed, "An open exit behind possible traps: from 90% HP it walks out instead of waiting for minutes."),
            new(NoteKind.Improved, "Tanks under Amnesia leave coffers with three or more monsters asleep around them."),
        ]),
        new("0.1.14", "Out of the dead ends", [
            new(NoteKind.Fixed, "Walking back and forth in one spot with possible traps on every way out: it gets out at once instead of starting over (thanks to a player's report)."),
            new(NoteKind.Fixed, "Answers to bug reports also reach those who sent them from an older version."),
        ]),
        new("0.1.13", "The dev has responded", [
            new(NoteKind.Added, "Answers to your bug reports: when there is one, \"The dev has responded\" shows in the overlay and the main window. Click it to read the answer and where your report stands."),
        ]),
        new("0.1.12", "Traps and blame", [
            new(NoteKind.Fixed, "The HP you lose when a trap's transformation wears off is no longer blamed on a monster."),
        ]),
        new("0.1.11", "Safer bosses", [
            new(NoteKind.Fixed, "Bosses: tanks and melee no longer hold on to the boss for too long before moving to safety."),
            new(NoteKind.Improved, "Getting behind a monster no longer leads into another one's attack."),
            new(NoteKind.Fixed, "Circles that fall on the ground are left by their own middle, not the caster's."),
            new(NoteKind.Fixed, "The ally called by a magicite is no longer counted as a monster, and nothing is learned from its spells."),
        ]),
        new("0.1.10", "Better dodges, safer tanks", [
            new(NoteKind.Improved, "Tanks pull smaller packs from floor 61, where monsters hit much harder."),
            new(NoteKind.Improved, "Regeneration potions from floor 71 are only used when the fight hurts."),
            new(NoteKind.Fixed, "Attacks that come in two parts: the bot no longer walks back in before the second one lands."),
            new(NoteKind.Improved, "When two attacks overlap, it picks the way out that is clear of both, or stuns one of them."),
            new(NoteKind.Improved, "Bosses up to floor 50: tanks and melee keep hitting until it's really time to move."),
            new(NoteKind.Improved, "Interrupts and stuns are saved for the attacks that need them, and only used in reach."),
            new(NoteKind.Fixed, "No more waiting in an empty room when possible traps surround the way on."),
            new(NoteKind.Fixed, "A trip out for potions always comes back with some."),
        ]),
        new("0.1.9", "Better footwork, fewer lost coffers", [
            new(NoteKind.Fixed, "The end of a run: the last floor counts as cleared as soon as its exit is used, and the duty is never left while the next floor is still loading."),
            new(NoteKind.Fixed, "A cone and a wide blast cast at the same time: the bot walks once to a spot safe from both, instead of turning back and forth between the two."),
            new(NoteKind.Fixed, "Coffers: some were given up without even a look, after another one couldn't be reached. Each coffer now gets its own try."),
            new(NoteKind.Improved, "A coffer waiting for a pomander to be used is opened before stopping to eat, and an empty room is left at once."),
            new(NoteKind.Improved, "Attacks that hit one half of the room and then the other: the bot takes the free side and crosses over for the second half."),
            new(NoteKind.Fixed, "Where the walking map has a gap, the bot walks straight on past it instead of standing there."),
        ]),
        new("0.1.8", "Tell us what went wrong", [
            new(NoteKind.Added, "\"Report a bug\", in the overlay and in Diagnostics: tell us what went wrong without leaving the game. The plugin's log goes with it unless you leave it out, without your character's name. Every report is read."),
            new(NoteKind.Fixed, "A coffer with a pomander you have three of: the bot uses one and opens it again to be back at three. It sometimes tried again too early and lost one."),
            new(NoteKind.Fixed, "Changing the save slot while at the entrance counts at once. If the game refuses a slot four times in a row, the bot stops and says so."),
            new(NoteKind.Improved, "Tomestones: if Knightshopper hasn't been told to buy for this plugin, the settings and the start of a run say so and show where to allow it."),
        ]),
        new("0.1.7", "Hit from across the room", [
            new(NoteKind.Fixed, "Between fights the bot stood still under an attack cast on it from afar. On floor 71 a Heavenly Ichijama killed it that way while it rested. Now it steps out at once, on every job."),
            new(NoteKind.Improved, "Magicite is kept for real trouble: under 20% HP with one monster on us, under 40% with two or more."),
            new(NoteKind.Improved, "Petrification is used on crowds, not to escape one or two monsters. While they're stone the bot goes from one to the next instead of resting."),
            new(NoteKind.Improved, "Concealment gets you past monsters guarding an open exit, without a fight."),
            new(NoteKind.Improved, "Floors without natural regen: the regen potion is used under 60% HP between fights, and jobs other than tanks pull pairs apart."),
            new(NoteKind.Improved, "Standing in two attacks at once, the bot steps out sooner."),
        ]),
        new("0.1.6", "The hoard and its coffer", [
            new(NoteKind.Improved, "The Accursed Hoard's coffer is opened as soon as it's dug up, before anything else on the floor."),
            new(NoteKind.Fixed, "The hoard counter goes up when that coffer is opened. In 0.1.5 it could stay where it was."),
            new(NoteKind.Fixed, "A coffer with a possible trap on the way was given up for the whole floor. Now it's tried again from other places."),
            new(NoteKind.Fixed, "A coffer left because monsters slept around it is taken once they're gone."),
            new(NoteKind.Improved, "While resting, the bot doesn't drink a Super-Potion on top of a regen. On floors where HP doesn't come back by itself, it waits for a Super-Potion that's almost ready instead of using an Empyrean Potion."),
        ]),
        new("0.1.5", "Friends, silver and potions", [
            new(NoteKind.Added, "Komainu, Inugami and Senri: when one is close and the way is safe, the bot walks up to it for its buff. The overlay shows the buff and its time left."),
            new(NoteKind.Fixed, "Silver coffers are still opened when your aetherpool is full: they can hold magicite."),
            new(NoteKind.Changed, "Potions are bought between sets whenever fewer than 20 Empyrean Potions are left, in stacks of 20. From floor 71 it buys up to 80."),
            new(NoteKind.Improved, "Super-Potions are counted and drunk like Max-Potions, high quality included, the strongest first. Empyrean Potions no longer go over a regen that's still running."),
            new(NoteKind.Improved, "Monsters whose bite leaves Frostbite (72-75) die first when they come in a group."),
            new(NoteKind.Improved, "Warrior: under Raw Intuition it uses AoE from two monsters up, to heal more."),
            new(NoteKind.Fixed, "A coffer with a pomander you're full on is left alone on floors where items are blocked. The bot kept trying to use one."),
            new(NoteKind.Fixed, "After an otter trap the bot can rest again."),
            new(NoteKind.Fixed, "The hoard counter goes up when the coffer is opened, not when the hoard is found."),
            new(NoteKind.Changed, "Overlay: EchoAI's danger is a live line of the last minute, with what it's looking at. Food and stat potions are among the buffs."),
        ]),
        new("0.1.4", "No more standing around", [
            new(NoteKind.Fixed, "Tanks from floor 61 no longer stand still for up to 75 seconds until a defensive is back. They wait only when one is 15 seconds away or less."),
            new(NoteKind.Improved, "EchoAI also looks at the hits you take, how fast the monsters are dying, their next cast and how low your HP has been. It now sees six dangers in ten coming, with the same number of warnings. It still only watches."),
            new(NoteKind.Changed, "Overlay: EchoAI and what the plugin has learned share one section, EchoAI Learning Model. It says how many dangers EchoAI saw coming, and keeps count across restarts."),
        ]),
        new("0.1.3", "EchoAI starts watching", [
            new(NoteKind.Added, "EchoAI, the plugin's own model: in every fight the overlay shows how likely your HP is to fall under 30% in the next ten seconds, why, and how its warnings turned out. It runs on your PC and for now only watches. The fight recordings you share train it, and the plan is to let it make decisions; Settings turn sharing off."),
            new(NoteKind.Improved, "With three Petrifications or three Frailties held, one is used on the next group of monsters. Two stay for emergencies."),
            new(NoteKind.Improved, "With three Concealments held, one gets you past a dangerous monster once the way out is open, on every floor. Before, only from 71."),
            new(NoteKind.Added, "Fake Beacons: a Safety disarms them, and without one the bot rests to nearly full HP before stepping on an exit it isn't sure of."),
            new(NoteKind.Improved, "Up to floor 30 the last Serenity is kept from Amnesia, unless HP runs low."),
            new(NoteKind.Changed, "Floor reports also say which pomanders and stones you held when the floor began."),
        ]),
        new("0.1.2", "Amnesia", [
            new(NoteKind.Fixed, "Amnesia: Serenity is used in a fight too. With the exit open the last one is kept for a later floor."),
            new(NoteKind.Fixed, "With no second life ready, a stone waits for 40% HP. On hard floors it went at 65% with one monster on us."),
            new(NoteKind.Fixed, "Backing away from a pull no longer walks over a known trap."),
            new(NoteKind.Fixed, "A tank's invulnerability is no longer spent on casts that never did any damage."),
            new(NoteKind.Fixed, "Heavenly Ichijama is left alone while something else is on us."),
            new(NoteKind.Added, "Heavenly Shitaibana (67-69): away from it when its poison mist is due. It has no cast to see."),
            new(NoteKind.Improved, "In a set we don't know yet a tank pulls no more at once than in the one before."),
            new(NoteKind.Improved, "Time is kept for a boss we haven't met yet."),
            new(NoteKind.Improved, "Coffers left for the traps around them are tried again after a Safety or a Sight."),
        ]),
        new("0.1.1", "Two Nagas", [
            new(NoteKind.Fixed, "With two Nagas in the fight (51-54) the interrupt was never used on Baleful Roar."),
            new(NoteKind.Improved, "Silver coffers on 31-60: a few seconds of rest when only HP is missing, and a long floor no longer rules them out while the set has time."),
        ]),
        new("0.1.0", "Heaven-on-High", [
            new(NoteKind.Added, "Heaven-on-High solo, floors 1 to 100, on the same core as AutoPalace and AutoOrthos."),
            new(NoteKind.Added, "Kyusei's menus, save slots, every floor and boss, and the trip back for the next set, with one button."),
            new(NoteKind.Added, "Its own rules for pomanders and magicite: the last ones are kept for the floors that end runs."),
            new(NoteKind.Added, "Empyrean Potions bought from the Confederate custodian when they run low, and Max-Potions drunk as they drop."),
            new(NoteKind.Added, "Silver coffers off the way on floors 31-60, for the aetherpool, only close to full HP: some blow up."),
        ]),
    ];
}
